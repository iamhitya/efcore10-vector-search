using Microsoft.Data.SqlTypes;

namespace EFCore10VectorSimilaritySearch.Entities;

public sealed class Document
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public SqlVector<float> Embedding { get; set; }
}