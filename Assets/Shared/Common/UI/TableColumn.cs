namespace GameHub.Common
{
    public sealed record TableColumn(string Header, float Width = 0f, float Weight = 1f, TextAlign Align = TextAlign.Left);
}
