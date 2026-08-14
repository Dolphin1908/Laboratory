using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces
{
    public interface INestedNavigation
    {
        bool CanGoBack();

        void GoBack();

        void Reset();
    }
}
