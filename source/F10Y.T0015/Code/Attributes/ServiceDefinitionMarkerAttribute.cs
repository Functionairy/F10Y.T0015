using System;

using F10Y.T0000;


namespace F10Y.T0015
{
    /// <summary>
    /// Marks an interface as being a service definition. Not inherited.
    /// Also allows specifying that an interface is *not* a service definition. (Useful for decorating extraneous types that also happen to be in a service definition file.)
    /// </summary>
    [AttributeUsage(
        AttributeTargets.Interface,
        Inherited = false,
        AllowMultiple = false
        )]
    [MarkerAttributeMarker]
    public sealed class ServiceDefinitionMarkerAttribute : Attribute
    {
        public bool Is_ServiceDefinition { get; }


        public ServiceDefinitionMarkerAttribute(
            bool is_ServiceDefinition = true)
        {
            this.Is_ServiceDefinition = is_ServiceDefinition;
        }
    }
}
