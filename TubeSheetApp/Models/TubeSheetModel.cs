using TubeSheetLib;

namespace TubeSheetApp.Models
{
    public static class TubeSheetModel
    {
        public static PatternType ParsePattern(string patternName) =>
            patternName switch
            {
                "RotatedTriangular" => PatternType.RotatedTriangular,
                "Square" => PatternType.Square,
                "RotatedSquare" => PatternType.RotatedSquare,
                _ => PatternType.Triangular,
            };

        public static TubeSheetInput CreateTubeSheetInput(
            double tubeOD,
            double pitch,
            PatternType pattern,
            double tubeSheetDiameter,
            double passPartitionWidth,
            int numberOfPasses) =>
            new(
                tubeOD,
                pitch,
                pattern,
                tubeSheetDiameter,
                passPartitionWidth,
                numberOfPasses);

        public static BundleDesignInput CreateBundleDesignInput(
            double shellID,
            double tubeOD,
            double tubeID,
            double tubeLength,
            int numberOfPasses,
            double pitch,
            double shellFluidDensity,
            double shellFluidVelocity,
            double shellNozzleID,
            double shellFluidFlowrate,
            double tubeFluidDensity,
            double tubeFluidFlowrate) =>
            new(
                shellID,
                tubeOD,
                tubeID,
                tubeLength,
                0,
                numberOfPasses,
                pitch,
                shellFluidDensity,
                shellFluidVelocity,
                shellNozzleID,
                shellFluidFlowrate,
                tubeFluidDensity,
                tubeFluidFlowrate);
    }
}
