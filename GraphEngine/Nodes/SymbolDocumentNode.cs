// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class SymbolDocumentNode
{
    public SymbolDocumentInfo LinqDocument => this switch
    {
        { Language: Guid language, LanguageVendor: Guid languageVendor, DocumentType: Guid documentType } => Expression.SymbolDocument(FileName, language, languageVendor, documentType),
        { Language: Guid language, LanguageVendor: Guid languageVendor } => Expression.SymbolDocument(FileName, language, languageVendor),
        { Language: Guid language } => Expression.SymbolDocument(FileName, language),
        _ => Expression.SymbolDocument(FileName)
    };
}
