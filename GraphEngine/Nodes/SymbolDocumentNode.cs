// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class SymbolDocumentNode
{
    public Linq.SymbolDocumentInfo LinqDocument => this switch
    {
        { Language: Guid language, LanguageVendor: Guid languageVendor, DocumentType: Guid documentType } => Linq.Expression.SymbolDocument(FileName, language, languageVendor, documentType),
        { Language: Guid language, LanguageVendor: Guid languageVendor } => Linq.Expression.SymbolDocument(FileName, language, languageVendor),
        { Language: Guid language } => Linq.Expression.SymbolDocument(FileName, language),
        _ => Linq.Expression.SymbolDocument(FileName)
    };
}
