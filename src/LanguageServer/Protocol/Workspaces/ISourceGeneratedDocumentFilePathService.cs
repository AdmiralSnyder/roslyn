// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CodeAnalysis.Host;

namespace Microsoft.CodeAnalysis.LanguageServer;

/// <summary>
/// Implemented by hosts that show source generated documents to the user under an ordinary file path, instead of
/// under the <see cref="SourceGeneratedDocumentUri.Scheme"/> URI scheme.
/// </summary>
/// <remarks>
/// Visual Studio needs a real file on disk to open a document, so it opens a source generated document from a
/// placeholder file in a temporary directory. The LSP client then identifies that document by the placeholder's
/// <c>file://</c> URI, which matches no document in any solution. This service lets the LSP server map such a URI
/// back to the source generated document it stands for.
/// </remarks>
internal interface ISourceGeneratedDocumentFilePathService : IWorkspaceService
{
    /// <summary>
    /// Returns the identity of the source generated document the host shows under <paramref name="filePath"/>, if
    /// there is one. Can be called on any thread.
    /// </summary>
    bool TryGetSourceGeneratedDocumentIdentity(string filePath, out SourceGeneratedDocumentIdentity identity);
}
