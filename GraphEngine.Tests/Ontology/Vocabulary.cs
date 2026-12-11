// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests.Ontology;

internal static class Vocabulary
{
    private static readonly NodeFactory Factory = new(new NodeFactoryOptions());

    internal static IUriNode RdfType { get; } = AnyNode(RdfSpecsHelper.RdfType);

    internal static IUriNode SubClassOf { get; } = AnyNode(OntologyHelper.PropertySubClassOf);

    internal static IUriNode RdfsComment { get; } = AnyNode(OntologyHelper.PropertyComment);

    internal static IUriNode RdfsDomain { get; } = AnyNode(OntologyHelper.PropertyDomain);

    internal static IUriNode RdfsIsDefinedBy { get; } = AnyNode(OntologyHelper.PropertyIsDefinedBy);

    internal static IUriNode RdfsLabel { get; } = AnyNode(OntologyHelper.PropertyLabel);

    internal static IUriNode RdfsRange { get; } = AnyNode(OntologyHelper.PropertyRange);

    internal static IUriNode OwlOntology { get; } = AnyNode(OntologyHelper.OwlOntology);

    internal static IUriNode OwlClass { get; } = AnyNode(OntologyHelper.OwlClass);

    internal static IUriNode OwlDatatypeProperty { get; } = AnyNode(OntologyHelper.OwlDatatypeProperty);

    internal static IUriNode OwlObjectProperty { get; } = AnyNode(OntologyHelper.OwlObjectProperty);

    private static IUriNode AnyNode(string uri) => Factory.CreateUriNode(UriFactory.Create(uri));
}
