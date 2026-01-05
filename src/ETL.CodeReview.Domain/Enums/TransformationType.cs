namespace ETL.CodeReview.Domain.Enums;

/// <summary>
/// Transformation types - canonical representation across IICS and PowerCenter
/// </summary>
public enum TransformationType
{
    Source,
    Target,
    Expression,
    Filter,
    Joiner,
    Lookup,
    Aggregator,
    Router,
    Sorter,
    Union,
    Rank,
    UpdateStrategy,
    Sequence,
    StoredProcedure,
    JavaTransformation,
    Normalizer,
    XMLSource,
    XMLTarget,
    Custom,
    Unknown
}
