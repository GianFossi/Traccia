// Author: Gianluca Anfossi
// Created: 2026-09-01
// Purpose: JSON persistence for domain defaults, procedure options and paths.

namespace Tracciatura.Infrastructure

open System
open System.IO
open System.Text.Json
open Tracciatura.Domain

/// <summary>
/// Reads and writes domain defaults, procedure options and paths.
/// </summary>
module ConfigurationStore =

    let private jsonOptions =
        let options = JsonSerializerOptions(WriteIndented = true)
        options.PropertyNameCaseInsensitive <- true
        options

    let private ensureParentDirectory (filePath: string) =
        let directory = Path.GetDirectoryName filePath

        if not (String.IsNullOrWhiteSpace directory) then
            Directory.CreateDirectory directory |> ignore

    let read (filePath: string) : DomainConfiguration =
        let json = File.ReadAllText filePath

        let configuration =
            JsonSerializer.Deserialize<DomainConfiguration>(json, jsonOptions)

        if obj.ReferenceEquals(box configuration, null) then
            raise (
                InvalidDataException
                    "Configuration JSON did not contain domain defaults, options and paths."
            )
        else
            configuration

    let write (filePath: string) (configuration: DomainConfiguration) : unit =
        ensureParentDirectory filePath
        let json = JsonSerializer.Serialize(configuration, jsonOptions)
        File.WriteAllText(filePath, json)

    let loadOrDefault (filePath: string) : DomainConfiguration =
        if File.Exists filePath then
            read filePath
        else
            let configuration = DomainDefaults.configuration
            write filePath configuration
            configuration
