namespace QualitativeKpiSample.Models
{
    public class QualitativeKpi
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "Qualitative KPI";
        public List<ContentBlock> ContentBlocks { get; set; } = new();
        public LayoutTemplate Layout { get; set; } = LayoutTemplate.SingleColumn;
        public DateTime LastModified { get; set; } = DateTime.Now;
    }

    public enum LayoutTemplate
    {
        SingleColumn,
        TwoColumn,
        MagazineStyle,
        ImageFirst,
        TextFirst
    }
}