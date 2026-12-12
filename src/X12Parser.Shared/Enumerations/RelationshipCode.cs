namespace X12Parser.Shared.Enumerations
{
    using X12Parser.Shared.Attributes;

    public enum RelationshipCode
    {
        [EdiFieldValue("A")]
        Add,

        [EdiFieldValue("D")]
        Delete,

        [EdiFieldValue("I")]
        Include,

        [EdiFieldValue("O")]
        InformationOnly,

        [EdiFieldValue("S")]
        Substituted
    }
}
