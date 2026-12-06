using System;
using System.Collections.Generic;
using System.Text;

namespace BlApi
{
    public static class Factory
    {
        public static IBl Get() => new BlImplementation.Bl();
    }
}
