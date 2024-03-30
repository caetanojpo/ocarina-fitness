using System.Runtime.InteropServices;

namespace OcarinaFitnessApi.Domain.Exception
{
    public class ObjectNotFoundException : System.Exception
    {

        public ObjectNotFoundException(String objectName, string id) : base(objectName + " not found: " + id)
        {
        }

        public ObjectNotFoundException(String objectName, Guid id) : base(objectName + " not found by ID: " + id)
        {
        }

    }
}
