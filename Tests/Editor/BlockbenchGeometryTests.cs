using System.Collections.Generic;
using MartinCalander.BlockbenchImporter.MeshBuilders;
using MartinCalander.BlockbenchImporter.Model;
using NUnit.Framework;
using UnityEngine;

namespace MartinCalander.BlockbenchImporter.Tests
{
    public sealed class BlockbenchGeometryTests
    {
        [Test]
        public void CubeBuilder_AppliesInflateAndStretchAroundCenter()
        {
            var cube = new BbElement
            {
                name = "stretched",
                type = "cube",
                from = new[] { 0f, 0f, 0f },
                to = new[] { 2f, 4f, 6f },
                origin = new[] { 1f, 2f, 3f },
                inflate = 1f,
                stretch = new[] { 2f, 1f, 0.5f },
                faces = new Dictionary<string, BbFace>
                {
                    ["north"] = new BbFace { uv = new[] { 0f, 0f, 2f, 4f }, texture = 0 }
                }
            };

            CubeMeshResult result = CubeMeshBuilder.BuildCubeMesh(cube, new[] { 16, 16 }, 1);
            Assert.That(result.mesh.vertexCount, Is.EqualTo(4));
            Assert.That(result.mesh.indexFormat, Is.EqualTo(UnityEngine.Rendering.IndexFormat.UInt16));
            Assert.That(result.mesh.bounds.size.x, Is.EqualTo(8f).Within(0.0001f));
            Assert.That(result.mesh.bounds.size.y, Is.EqualTo(6f).Within(0.0001f));
            Object.DestroyImmediate(result.mesh);
        }

        [Test]
        public void CubeBuilder_WithoutEnabledFacesProducesNoMesh()
        {
            var cube = new BbElement
            {
                type = "cube",
                faces = new Dictionary<string, BbFace>
                {
                    ["north"] = new BbFace { uv = new[] { 0f, 0f, 16f, 16f }, enabled = false }
                }
            };

            Assert.That(CubeMeshBuilder.BuildCubeMesh(cube, new[] { 16, 16 }, 1).mesh, Is.Null);
        }

        [TestCase(90)]
        [TestCase(-270)]
        [TestCase(450)]
        public void CubeBuilder_RespectsUvRotationAndNullFaces(int rotation)
        {
            var cube = new BbElement
            {
                type = "cube",
                from = new[] { 0f, 0f, 0f },
                to = new[] { 1f, 1f, 1f },
                origin = new[] { 0f, 0f, 0f },
                faces = new Dictionary<string, BbFace>
                {
                    ["north"] = new BbFace { uv = new[] { 0f, 0f, 8f, 4f }, rotation = rotation, texture = 0 },
                    ["south"] = new BbFace { enabled = false, texture = 0 }
                }
            };
            CubeMeshResult result = CubeMeshBuilder.BuildCubeMesh(cube, new[] { 16, 16 }, 1);
            Assert.That(result.mesh.vertexCount, Is.EqualTo(4));
            Assert.That(result.mesh.uv[0], Is.EqualTo(new Vector2(0.5f, 0.75f)));
            int[] triangles = result.mesh.triangles;
            Vector3[] vertices = result.mesh.vertices;
            Vector3 triangleNormal = Vector3.Cross(vertices[triangles[1]] - vertices[triangles[0]],
                vertices[triangles[2]] - vertices[triangles[0]]).normalized;
            Assert.That(Vector3.Dot(triangleNormal, result.mesh.normals[triangles[0]]), Is.GreaterThan(0.999f));
            Object.DestroyImmediate(result.mesh);
        }

        [Test]
        public void MeshBuilder_SortsQuadCornersAndSplitsThemLikeBlockbench()
        {
            // The stored order crosses itself, and the raised corner makes the choice of diagonal visible.
            var element = new BbElement
            {
                type = "mesh",
                vertices = new Dictionary<string, float[]>
                {
                    ["a"] = new[] { 0f, 0f, 0f }, ["b"] = new[] { 1f, 1f, 0f },
                    ["c"] = new[] { 1f, 0f, 0f }, ["d"] = new[] { 0f, 1f, 0.5f }
                },
                meshFaces = new Dictionary<string, BbMeshFace>
                {
                    ["face"] = new BbMeshFace
                    {
                        vertices = new List<string> { "a", "b", "c", "d" }, texture = 0,
                        uv = new Dictionary<string, float[]>
                        {
                            ["a"] = new[] { 0f, 16f }, ["b"] = new[] { 16f, 0f },
                            ["c"] = new[] { 16f, 16f }, ["d"] = new[] { 0f, 0f }
                        }
                    }
                }
            };

            CubeMeshResult result = MeshElementBuilder.BuildMeshElement(element, new[] { 16, 16 }, 1);

            Assert.That(result.sourceVertexIds, Is.EqualTo(new[] { "a", "c", "b", "d" }));
            Assert.That(result.mesh.triangles, Is.EqualTo(new[] { 0, 2, 1, 0, 3, 2 }));
            Vector3[] vertices = result.mesh.vertices;
            for (int index = 0; index < vertices.Length; index++)
                Assert.That(result.mesh.uv[index], Is.EqualTo(new Vector2(-vertices[index].x, vertices[index].y)));
            Object.DestroyImmediate(result.mesh);
        }

        [Test]
        public void CubeBuilder_KeepsFlatCubesApartAndNegativeSizesInsideOut()
        {
            var faces = new Dictionary<string, BbFace>();
            foreach (string face in new[] { "north", "south", "east", "west", "up", "down" })
                faces[face] = new BbFace { texture = 0 };
            var flat = new BbElement
            {
                type = "cube", from = new[] { 0f, 0f, 2f }, to = new[] { 4f, 4f, 2f }, faces = faces
            };
            var inverted = new BbElement
            {
                type = "cube", from = new[] { 0f, 0f, 4f }, to = new[] { 4f, 4f, 0f }, faces = faces
            };

            Mesh flatMesh = CubeMeshBuilder.BuildCubeMesh(flat, new[] { 16, 16 }, 1).mesh;
            Mesh invertedMesh = CubeMeshBuilder.BuildCubeMesh(inverted, new[] { 16, 16 }, 1).mesh;

            Assert.That(flatMesh.bounds.size.z, Is.EqualTo(0.001f).Within(0.0001f));
            int[] triangles = invertedMesh.triangles;
            Vector3[] vertices = invertedMesh.vertices;
            for (int index = 0; index < triangles.Length; index += 3)
            {
                Vector3 corner = vertices[triangles[index]];
                Vector3 facing = Vector3.Cross(vertices[triangles[index + 1]] - corner, vertices[triangles[index + 2]] - corner);
                Assert.That(Vector3.Dot(facing, invertedMesh.bounds.center - corner), Is.GreaterThan(0f));
            }
            Object.DestroyImmediate(flatMesh);
            Object.DestroyImmediate(invertedMesh);
        }

        [Test]
        public void CubeBuilder_AllFaceWindingsMatchOutwardNormals()
        {
            var faces = new Dictionary<string, BbFace>();
            foreach (string face in new[] { "north", "south", "east", "west", "up", "down" })
                faces[face] = new BbFace { texture = 0 };
            var cube = new BbElement
            {
                type = "cube", from = new[] { 0f, 0f, 0f }, to = new[] { 1f, 1f, 1f },
                origin = new[] { 0f, 0f, 0f }, faces = faces
            };
            CubeMeshResult result = CubeMeshBuilder.BuildCubeMesh(cube, new[] { 16, 16 }, 1);
            int[] triangles = result.mesh.triangles;
            Vector3[] vertices = result.mesh.vertices;
            Vector3[] normals = result.mesh.normals;
            for (int index = 0; index < triangles.Length; index += 3)
            {
                Vector3 actual = Vector3.Cross(vertices[triangles[index + 1]] - vertices[triangles[index]],
                    vertices[triangles[index + 2]] - vertices[triangles[index]]).normalized;
                Assert.That(Vector3.Dot(actual, normals[triangles[index]]), Is.GreaterThan(0.999f));
            }
            Object.DestroyImmediate(result.mesh);
        }
    }
}
