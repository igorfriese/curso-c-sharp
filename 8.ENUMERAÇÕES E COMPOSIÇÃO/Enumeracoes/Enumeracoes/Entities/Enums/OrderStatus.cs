using System;
using System.Collections.Generic;
using System.Text;

namespace Enumeracoes.Entities.Enums
{
    enum OrderStatus : int
    {
        PendingPayment = 0,
        Processing = 1,
        Shiped = 2,
        Delivered = 3
    }
}
