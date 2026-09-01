// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: ASCII DXF writer for calculated tubesheet layout results.

namespace Tracciatura.Infrastructure.Dxf

open System.Text
open Tracciatura.Domain

/// <summary>
/// Creates ASCII DXF files for generated tubesheet layouts.
/// </summary>
module Writer =

    /// <summary>
    /// Builds a minimal R12-compatible DXF containing the sheet outline, OTL,
    /// optional ITL and all hole circles.
    /// </summary>
    let build (result: DomainResult) : string =
        let builder = StringBuilder()

        Helpers.appendSectionStart builder "HEADER"
        Helpers.appendPair builder 9 "$ACADVER"
        Helpers.appendPair builder 1 "AC1009"
        Helpers.appendSectionEnd builder

        Helpers.appendSectionStart builder "ENTITIES"
        Helpers.appendCircle builder "SHEET_OUTLINE" 0.0 0.0 result.OuterRadius

        if result.OuterTubeLimit > 0.0 then
            Helpers.appendCircle builder "OUTER_TUBE_LIMIT" 0.0 0.0 (result.OuterTubeLimit / 2.0)

        if result.InnerTubeLimit > 0.0 then
            Helpers.appendCircle builder "INNER_TUBE_LIMIT" 0.0 0.0 (result.InnerTubeLimit / 2.0)

        for hole in result.Holes do
            Helpers.appendCircle builder "TUBE_HOLES" hole.X hole.Y result.HoleRadius

        Helpers.appendSectionEnd builder
        Helpers.appendPair builder 0 "EOF"
        builder.ToString()
