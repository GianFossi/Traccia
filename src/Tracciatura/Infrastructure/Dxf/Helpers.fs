// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: Common DXF group-code commands, formatting and text file helpers.

namespace Tracciatura.Infrastructure.Dxf

open System
open System.Globalization
open System.IO
open System.Text

/// <summary>
/// Common helpers for DXF commands and file operations.
/// </summary>
module Helpers =

    let invariant (value: float) =
        value.ToString("0.######", CultureInfo.InvariantCulture)

    let appendPair (builder: StringBuilder) (code: int) (value: string) =
        builder.AppendLine(string code).AppendLine(value) |> ignore

    let appendSectionStart builder name =
        appendPair builder 0 "SECTION"
        appendPair builder 2 name

    let appendSectionEnd builder = appendPair builder 0 "ENDSEC"

    let appendCircle builder layer x y radius =
        appendPair builder 0 "CIRCLE"
        appendPair builder 8 layer
        appendPair builder 10 (invariant x)
        appendPair builder 20 (invariant y)
        appendPair builder 30 "0"
        appendPair builder 40 (invariant radius)

    let ensureParentDirectory (filePath: string) =
        let directory = Path.GetDirectoryName filePath

        if not (String.IsNullOrWhiteSpace directory) then
            Directory.CreateDirectory directory |> ignore

    let readText (filePath: string) = File.ReadAllText filePath

    let writeText (filePath: string) (content: string) =
        ensureParentDirectory filePath
        File.WriteAllText(filePath, content)
