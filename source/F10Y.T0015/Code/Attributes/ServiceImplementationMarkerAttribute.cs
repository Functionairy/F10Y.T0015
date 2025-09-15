using System;

using F10Y.T0000;


namespace F10Y.T0015
{
    /// <summary>
    /// Marks a class as being a service implementation (in cases where the service implemenation is in a code file outside the usual service implementations directory).
    /// Also allows marking a class as *not* being a service implementation. (Useful for decorating extraneous classes that happen to be in a service implementation code file.
    /// </summary>
    [AttributeUsage(
        AttributeTargets.Class,
        AllowMultiple = false,
        Inherited = false)]
    [MarkerAttributeMarker]
    public class ServiceImplementationMarkerAttribute : Attribute
    {
        public bool Is_ServiceImplementation { get; }


        public ServiceImplementationMarkerAttribute(
            bool is_ServiceImplementation = true)
        {
            this.Is_ServiceImplementation = is_ServiceImplementation;
        }
    }
}
