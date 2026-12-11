// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class SymbolDocument(GraphWrapperNode node) : Node(node)
{
    public string FileName
    {
        get => this.Singular(SymbolDocumentFileName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(SymbolDocumentFileName, value);
    }

    public Guid? Language
    {
        get => this.Singular(SymbolDocumentLanguage, AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentLanguage, value, NodeFromGuid);
    }

    public Guid? LanguageVendor
    {
        get => this.Singular(SymbolDocumentLanguageVendor, AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentLanguageVendor, value, NodeFromGuid);
    }

    public Guid? DocumentType
    {
        get => this.Singular(SymbolDocumentDocumentType, AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentDocumentType, value, NodeFromGuid);
    }

    public Linq.SymbolDocumentInfo LinqDocument => this switch
    {
        { Language: Guid language, LanguageVendor: Guid languageVendor, DocumentType: Guid documentType } => Linq.Expression.SymbolDocument(FileName, language, languageVendor, documentType),
        { Language: Guid language, LanguageVendor: Guid languageVendor } => Linq.Expression.SymbolDocument(FileName, language, languageVendor),
        { Language: Guid language } => Linq.Expression.SymbolDocument(FileName, language),
        _ => Linq.Expression.SymbolDocument(FileName)
    };
}
