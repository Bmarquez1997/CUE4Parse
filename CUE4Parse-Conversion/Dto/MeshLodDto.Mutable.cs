using CUE4Parse.UE4.Objects.Core.Math;
using CUE4Parse.UE4.Objects.Meshes;
using CUE4Parse_Conversion.Options;

namespace CUE4Parse_Conversion.Dto;

public partial class MeshLodDto<TVertex>
{
    internal static MeshLodDto<MeshVertex> FromMutable(
        StaticMeshDto owner,
        ExportOptions options,
        uint sourceLodIndex,
        uint[] indices,
        MeshVertex[] vertices,
        MeshSectionDto[] sections,
        FMeshUVFloat[][] extraUvs,
        FColor[]? vertexColors = null)
    {
        return new MeshLodDto<MeshVertex>(owner, options, sourceLodIndex, indices, vertices, sections, extraUvs, vertexColors);
    }
}
