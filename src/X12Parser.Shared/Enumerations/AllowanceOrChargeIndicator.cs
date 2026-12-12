namespace X12Parser.Shared.Enumerations
{
    using X12Parser.Shared.Attributes;

    public enum AllowanceOrChargeIndicator
    {
        [EdiFieldValue("A")]
        Allowance,

        [EdiFieldValue("C")]
        Charge,

        [EdiFieldValue("N")]
        NoAllowanceOrCharge,

        [EdiFieldValue("P")]
        Promotion,

        [EdiFieldValue("Q")]
        ChargeRequest,

        [EdiFieldValue("R")]
        AllowanceRequest,

        [EdiFieldValue("S")]
        Service
    }
}
