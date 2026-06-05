// using System.Collections;
// using NUnit.Framework;
// using UnityEngine;
// using UnityEngine.TestTools;

// public class GridMapTests
// {
//     private GameObject _mapObject;
//     private GridMap _map;


//     [UnitySetUp]
//     public IEnumerator SetUp()
//     {
//         _mapObject = new GameObject();
//         _mapObject.SetActive(false);
//         _map = _mapObject.AddComponent<GridMap>();
//         _map.size = new Cell(10, 10);
//         _map.cellSize = new Vector2(1, 1);
//         _map.Awake();
//         _mapObject.SetActive(true);
//         yield return null;
//     }

//     [Test]
//     public void PlaceObject()
//     {
//         GameObject objGO = new GameObject();
//         GridObject obj = objGO.AddComponent<GridObject>();
//         obj.size = new Cell(1, 1);

//         _map.PlaceObject(obj, new CellRect(new Cell(0, 0), new Cell(0, 0)));
//         Assert.AreEqual(new Vector3(-4.5f, 0.5f, 4.5f), obj.transform.position);
//     }

//     [Test]
//     public void PlaceObject_Overlaps()
//     {
//         GameObject objGO = new GameObject();
//         GridObject obj = objGO.AddComponent<GridObject>();
//         obj.size = new Cell(1, 1);

//         _map.PlaceObject(obj, new CellRect(new Cell(0, 0), new Cell(0, 0)));

//         GameObject obj2GO = new GameObject();
//         GridObject obj2 = obj2GO.AddComponent<GridObject>();
//         obj2.size = new Cell(1, 1);
//         Assert.Throws<GridObjectPlacementException>(() => _map.PlaceObject(obj2, new CellRect(new Cell(0, 0), new Cell(0, 0))));
//     }



//     [UnityTearDown]
//     public IEnumerator TearDown()
//     {
//         Object.Destroy(_mapObject);
//         yield return null;
//     }
// }
