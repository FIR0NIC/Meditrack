    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace MediTrack
    {
        public class InvalidFieldException : Exception
        {
            public Control Field { get; }

            public InvalidFieldException(string message, Control field) : base(message)
            {
                Field = field;
            }
        }
    }
