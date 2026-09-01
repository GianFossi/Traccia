using System.Windows.Media;

namespace TubeSheetApp.ViewModels
{
    public class CheckResultViewModel
    {
        public string Parameter { get; }
        public string Value { get; }
        public string Limit { get; }
        public string Unit { get; }
        public string Status { get; }
        public string Message { get; }
        public Brush StatusColor { get; }

        public CheckResultViewModel(TubeSheetLib.CheckResult r)
        {
            Parameter = r.Parameter;
            Value = r.Value.ToString("G4");
            Limit = r.Limit.ToString("G4");
            Unit = r.Unit;
            Status = r.IsOK ? "✔" : "✘";
            Message = r.Message;
            StatusColor = r.IsOK ? Brushes.Green : Brushes.Red;
        }
    }
}
