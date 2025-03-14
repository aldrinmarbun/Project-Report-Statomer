namespace TaxIdnProject.InternalService
{
    public class UniversalLockSevice
    {
        public Object __lockingObject;

        public UniversalLockSevice() {
            this.__lockingObject = new object();
        }
    }
}
