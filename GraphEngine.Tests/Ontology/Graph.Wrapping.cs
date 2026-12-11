// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests.Ontology;

public partial class Graph : WrapperGraph
{
    public IEnumerable<ResourceNode> Ontologies => this.InstancesOf(Vocabulary.OwlOntology, ResourceNode.Wrap)!;

    public IEnumerable<ClassNode> Classes => this.InstancesOf(Vocabulary.OwlClass, ClassNode.Wrap)!;

    public IEnumerable<PropertyNode> ObjectProperties => this.InstancesOf(Vocabulary.OwlObjectProperty, PropertyNode.Wrap)!;

    public IEnumerable<PropertyNode> DatatypeProperties => this.InstancesOf(Vocabulary.OwlDatatypeProperty, PropertyNode.Wrap)!;
}
