// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public partial class Graph : WrapperGraph
{
    public IEnumerable<Resource> Ontologies => this.InstancesOf(Vocabulary.OwlOntology, Resource.Wrap)!;

    public IEnumerable<Class> Classes => this.InstancesOf(Vocabulary.OwlClass, Class.Wrap)!;

    public IEnumerable<Property> ObjectProperties => this.InstancesOf(Vocabulary.OwlObjectProperty, Property.Wrap)!;

    public IEnumerable<Property> DatatypeProperties => this.InstancesOf(Vocabulary.OwlDatatypeProperty, Property.Wrap)!;
}
