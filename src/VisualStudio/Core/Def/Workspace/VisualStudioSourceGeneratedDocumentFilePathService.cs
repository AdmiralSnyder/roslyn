// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Host;
using Microsoft.CodeAnalysis.Host.Mef;
using Microsoft.CodeAnalysis.LanguageServer;

namespace Microsoft.VisualStudio.LanguageServices.Implementation;

/// <summary>
/// Lets the LSP server recognize the placeholder file paths that <see cref="SourceGeneratedFileManager"/> opens
/// source generated documents from.
/// </summary>
/// <remarks>
/// This deliberately does not import <see cref="SourceGeneratedFileManager"/>: the LSP server asks on its own
/// threads, and asking must not be what creates the manager. The manager registers itself here instead; until it
/// exists, no source generated document has been given a file path.
/// </remarks>
[ExportWorkspaceService(typeof(ISourceGeneratedDocumentFilePathService), ServiceLayer.Host), Shared]
[Export(typeof(VisualStudioSourceGeneratedDocumentFilePathService))]
[method: ImportingConstructor]
[method: Obsolete(MefConstruction.ImportingConstructorMessage, error: true)]
internal sealed class VisualStudioSourceGeneratedDocumentFilePathService() : ISourceGeneratedDocumentFilePathService
{
    private volatile SourceGeneratedFileManager? _fileManager;

    internal void SetFileManager(SourceGeneratedFileManager fileManager)
        => _fileManager = fileManager;

    public bool TryGetSourceGeneratedDocumentIdentity(string filePath, out SourceGeneratedDocumentIdentity identity)
    {
        if (_fileManager is { } fileManager)
            return fileManager.TryGetGeneratedFileInformationFromAnyThread(filePath, out identity);

        identity = default;
        return false;
    }
}
