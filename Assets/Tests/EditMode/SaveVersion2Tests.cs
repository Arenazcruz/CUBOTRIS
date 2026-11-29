using System;
using System.IO;
using Cubotris.Gameplay;
using NUnit.Framework;
using UnityEngine;
namespace Cubotris.Tests
{
    public sealed class SaveVersion2Tests
    {
        private string directory,path;
        [SetUp] public void Before(){directory=Path.Combine(Path.GetTempPath(),"CubotrisSave2-"+Guid.NewGuid().ToString("N"));path=Path.Combine(directory,"continue.json");}
        [TearDown] public void After(){if(Directory.Exists(directory))Directory.Delete(directory,true);}
        private static string State(CubotrisSession s)=>JsonUtility.ToJson(s.Capture());
        private static bool IsNew(TetrominoType t)=>(int)t>(int)TetrominoType.L;
        private static SessionSnapshot Copy(SessionSnapshot s)=>JsonUtility.FromJson<SessionSnapshot>(JsonUtility.ToJson(s));

        // Juega hasta tener una pieza nueva en reserva y otra activa.
        private static CubotrisSession RingWithNewPieces()
        {
            var s=new CubotrisSession(source:new PieceBag(2024),garbageSeed:9,lineRule:LineRuleKind.Vuelta);
            for(int i=0;i<200 && !(s.Game.HeldPiece.HasValue && IsNew(s.Game.HeldPiece.Value) && IsNew(s.Game.Active.Type));i++)
            {
                Assert.That(s.Game.IsGameOver,Is.False,"La semilla debe dar piezas nuevas antes de perder.");
                if(IsNew(s.Game.Active.Type) && !s.Game.HeldPiece.HasValue && s.Game.CanHold)s.Game.Hold();
                else if(!IsNew(s.Game.Active.Type) || s.Game.HeldPiece.HasValue && !IsNew(s.Game.HeldPiece.Value))s.Game.HardDrop();
            }
            Assert.That(IsNew(s.Game.Active.Type) && IsNew(s.Game.HeldPiece.Value),Is.True);
            return s;
        }

        [Test] public void RingRoundTripKeepsRuleBagUnlocksAndNewPieces()
        {
            var session=RingWithNewPieces();session.AdvanceActiveTime(3.5);
            var data=session.Capture();
            Assert.That(data.version,Is.EqualTo(2));Assert.That(data.lineRule,Is.EqualTo(LineRuleKind.Vuelta));Assert.That(data.game.bag.pieces.Length,Is.EqualTo(8));
            var store=new SaveSlotStore(path);Assert.That(store.TrySave(session,out var error),Is.True,error);
            Assert.That(new SaveSlotStore(path).TryLoad(out var loaded,out error),Is.True,error);
            Assert.That(loaded.LineRule,Is.EqualTo(LineRuleKind.Vuelta));Assert.That(loaded.Bag,Is.Not.Null);
            Assert.That(loaded.Game.Active.Type,Is.EqualTo(session.Game.Active.Type));Assert.That(loaded.Game.HeldPiece,Is.EqualTo(session.Game.HeldPiece));
            Assert.That(State(loaded),Is.EqualTo(State(session)));
            for(int i=0;i<24 && !session.Game.IsGameOver;i++)
            {
                Assert.That(loaded.Game.NextPiece,Is.EqualTo(session.Game.NextPiece));
                session.Game.HardDrop();loaded.Game.HardDrop();
                Assert.That(loaded.Game.IsGameOver,Is.EqualTo(session.Game.IsGameOver));if(!session.Game.IsGameOver)Assert.That(State(loaded),Is.EqualTo(State(session)));
            }
        }

        [Test] public void OldVersionOneFileStillLoadsAsClassic()
        {
            var classic=new CubotrisSession(source:new SevenBag(31),garbageSeed:3);classic.Game.HardDrop();
            // Un guardado viejo: versión 1, sin lineRule ni totalLoops.
            string json=JsonUtility.ToJson(classic.Capture()).Replace("\"version\":2","\"version\":1").Replace(",\"lineRule\":0","").Replace(",\"totalLoops\":0","");
            Assert.That(json,Does.Contain("\"version\":1"));Assert.That(json,Does.Not.Contain("lineRule"));Assert.That(json,Does.Not.Contain("totalLoops"));
            Directory.CreateDirectory(directory);File.WriteAllText(path,json);
            Assert.That(new SaveSlotStore(path).TryLoad(out var loaded,out var error),Is.True,error);
            Assert.That(loaded.LineRule,Is.EqualTo(LineRuleKind.Clasico));Assert.That(loaded.Bag,Is.Null);
            Assert.That(loaded.Game.NextPiece,Is.EqualTo(classic.Game.NextPiece));
            var data=JsonUtility.FromJson<SessionSnapshot>(json);data.lineRule=LineRuleKind.Vuelta;
            Assert.Throws<InvalidDataException>(()=>CubotrisSession.Restore(data),"Una versión 1 no puede ser Vuelta.");
        }

        [Test] public void ValidationDependsOnTheRule()
        {
            var ring=RingWithNewPieces().Capture();
            var badBag=Copy(ring);badBag.game.bag.pieces=new[]{TetrominoType.I,TetrominoType.O,TetrominoType.T,TetrominoType.S,TetrominoType.Z,TetrominoType.J,TetrominoType.L};
            Assert.Throws<InvalidDataException>(()=>CubotrisSession.Restore(badBag),"Vuelta guarda bolsas de 8.");
            var locked=Copy(ring);locked.game.bag.totalLoops=locked.game.lines=0;for(int i=0;i<4;i++)locked.faceLines[i]=0;
            locked.game.bag.pieces[Array.FindIndex(locked.game.bag.pieces,IsNew)]=TetrominoType.Puente;
            Assert.Throws<InvalidDataException>(()=>CubotrisSession.Restore(locked),"Una pieza todavía bloqueada no puede estar en la bolsa.");

            var classic=new CubotrisSession(source:new SevenBag(8)).Capture();
            var cell=Copy(classic);cell.boards[0].cells[0]=(int)TetrominoType.Escalera;
            Assert.Throws<InvalidDataException>(()=>CubotrisSession.Restore(cell));
            var ringCell=Copy(ring);int free=Array.IndexOf(ringCell.boards[(ringCell.activeFace+2)%4].cells,-1);ringCell.boards[(ringCell.activeFace+2)%4].cells[free]=(int)TetrominoType.Escalera;
            Assert.That(CubotrisSession.Restore(ringCell),Is.Not.Null,"Celdas válidas: -1 hasta el último valor del enum.");
            var held=Copy(classic);held.game.held=(int)TetrominoType.Punto;
            Assert.Throws<InvalidDataException>(()=>CubotrisSession.Restore(held));
        }
    }
}
