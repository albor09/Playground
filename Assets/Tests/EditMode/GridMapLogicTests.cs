// using System.Collections;
// using NUnit.Framework;
// using UnityEngine;
// public class GridMapLogicTests
// {

//     [Test]
//     public void VectorToCell()
//     {
//         GridMapLogic map = new GridMapLogic(size: new Cell(10, 10), cellSize: new Vector2(1, 1), mapPosition: Vector2.zero);

//         Assert.AreEqual(new Cell(0, 0), map.VectorToCell(new Vector3(-4.5f, 0, 4.5f)));
//         Assert.AreEqual(new Cell(4, 4), map.VectorToCell(new Vector3(-0.5f, 0, 0.5f)));
//         Assert.AreEqual(new Cell(9, 9), map.VectorToCell(new Vector3(4.5f, 0, -4.5f)));

//         map.MapPosition = new Vector2(10, 10);
//         Assert.AreEqual(new Cell(0, 0), map.VectorToCell(new Vector3(5.5f, 0, 14.5f)));
//         Assert.AreEqual(new Cell(4, 4), map.VectorToCell(new Vector3(9.5f, 0, 10.5f)));
//         Assert.AreEqual(new Cell(9, 9), map.VectorToCell(new Vector3(14.5f, 0, 5.5f)));

//         map.MapPosition = new Vector2(-5, -5);
//         Assert.AreEqual(new Cell(0, 0), map.VectorToCell(new Vector3(-9.5f, 0, -0.5f)));
//         Assert.AreEqual(new Cell(4, 4), map.VectorToCell(new Vector3(-5.5f, 0, -4.5f)));
//         Assert.AreEqual(new Cell(9, 9), map.VectorToCell(new Vector3(-0.5f, 0, -9.5f)));
//     }

//     [Test]
//     public void VectorToCellClamped()
//     {
//         GridMapLogic map = new GridMapLogic(size: new Cell(10, 10), cellSize: new Vector2(1, 1), mapPosition: Vector2.zero);

//         Assert.AreEqual(new Cell(0, 0), map.VectorToCellClamped(new Vector3(-100f, 0, 100f)));
//         Assert.AreEqual(new Cell(9, 9), map.VectorToCellClamped(new Vector3(100f, 0, -100f)));
//         Assert.AreEqual(new Cell(9, 0), map.VectorToCellClamped(new Vector3(100f, 0, 4.5f)));
//     }

//     [Test]
//     public void CellToVector()
//     {
//         GridMapLogic map = new GridMapLogic(size: new Cell(10, 10), cellSize: new Vector2(1, 1), mapPosition: Vector2.zero);
//         Assert.AreEqual(new Vector3(-4.5f, 0, 4.5f), map.CellToVectorClamped(new Cell(0, 0)));
//         Assert.AreEqual(new Vector3(-0.5f, 0, 0.5f), map.CellToVectorClamped(new Cell(4, 4)));
//         Assert.AreEqual(new Vector3(4.5f, 0, -4.5f), map.CellToVectorClamped(new Cell(9, 9)));

//         map.MapPosition = new Vector2(10, 10);
//         Assert.AreEqual(new Vector3(5.5f, 0, 14.5f), map.CellToVectorClamped(new Cell(0, 0)));
//         Assert.AreEqual(new Vector3(9.5f, 0, 10.5f), map.CellToVectorClamped(new Cell(4, 4)));
//         Assert.AreEqual(new Vector3(14.5f, 0, 5.5f), map.CellToVectorClamped(new Cell(9, 9)));

//         map.MapPosition = new Vector2(-5, -5);
//         Assert.AreEqual(new Vector3(-9.5f, 0, -0.5f), map.CellToVectorClamped(new Cell(0, 0)));
//         Assert.AreEqual(new Vector3(-5.5f, 0, -4.5f), map.CellToVectorClamped(new Cell(4, 4)));
//         Assert.AreEqual(new Vector3(-0.5f, 0, -9.5f), map.CellToVectorClamped(new Cell(9, 9)));
//     }

//     [Test]
//     public void VectorToCellRect()
//     {
//         GridMapLogic map = new GridMapLogic(size: new Cell(10, 10), cellSize: new Vector2(1, 1), mapPosition: Vector2.zero);

//         CellRect rect = map.VectorToCellRect(new Vector3(0.1f, 0, -0.1f), new Cell(2, 2));
//         Assert.AreEqual(new CellRect(new Cell(4, 4), new Cell(5, 5)), rect);
//         rect = map.VectorToCellRect(new Vector3(-4.5f, 0, 4.5f), new Cell(2, 2));
//         Assert.AreEqual(new CellRect(new Cell(0, 0), new Cell(1, 1)), rect);
//     }

//     [Test]
//     public void CellRectToVector()
//     {
//         GridMapLogic map = new GridMapLogic(size: new Cell(10, 10), cellSize: new Vector2(1, 1), mapPosition: Vector2.zero);

//         Assert.AreEqual(new Vector3(-4f, 0, 4.0f), map.CellRectToVector(new CellRect(new Cell(0, 0), new Cell(1, 1))));
//         Assert.AreEqual(new Vector3(0, 0, 0), map.CellRectToVector(new CellRect(new Cell(0, 0), new Cell(9, 9))));
//         Assert.AreEqual(new Vector3(-4.5f, 0, 4.5f), map.CellRectToVector(new CellRect(new Cell(0, 0), new Cell(0, 0))));

//     }
// }
