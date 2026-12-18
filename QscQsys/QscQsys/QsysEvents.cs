using System;
using System.Collections.Generic;
using QscQsys.Intermediaries;

namespace QscQsys
{
    public sealed class QsysStateData
    {
        private readonly string _type;
        private readonly string _name;
        private readonly double _value;
        private readonly double _position;
        private readonly string _stringValue;
        private readonly List<string> _choices;

        public string Type { get { return _type; } }
        public string Name { get { return _name; } }
        public double Value { get { return _value; } }
        public double Position {get { return _position; }}
        public string StringValue {get { return _stringValue; }}
        public IEnumerable<string> Choices {get { return _choices.ToArray(); }}

        public bool BoolValue
        {
            get { return Math.Abs(_value) > QsysCore.TOLERANCE; }
        }

        public QsysStateData(string type, string name, double value, double position, string stringValue,
                             IEnumerable<string> choices)
        {
            _type = type;
            _name = name;
            _value = value;
            _position = position;
            _stringValue = stringValue;
            
            _choices = new List<string>();
            if (choices != null)
                _choices.AddRange(choices);

        }
    }

    /// <summary>
    /// A message received from a Core, before the library parses it. Set Handled to stop the library parsing it,
    /// for example for the response to a request sent with QsysCore.SendRaw.
    /// </summary>
    public sealed class QsysRawResponseEventArgs : EventArgs
    {
        private readonly bool _fromPrimary;
        private readonly string _response;

        public QsysRawResponseEventArgs(bool fromPrimary, string response)
        {
            _fromPrimary = fromPrimary;
            _response = response;
        }

        /// <summary>True when the message came from the primary Core, false from the backup.</summary>
        public bool FromPrimary { get { return _fromPrimary; } }

        /// <summary>One JSON-RPC message, without its null terminator.</summary>
        public string Response { get { return _response; } }

        /// <summary>Set true when the message has been dealt with and the library should not parse it.</summary>
        public bool Handled { get; set; }
    }

    /// <summary>
    /// Used only for internal methods.
    /// </summary>
    public sealed class QsysInternalEventsArgs : EventArgs
    {
        private readonly QsysStateData _data;

        public QsysStateData Data { get { return _data; } }

        public string Type { get { return Data.Type; } }
        public string Name { get { return Data.Name; } }

        public double Value { get { return Data.Value; } }

        public double Position { get { return Data.Position; } }
        public string StringValue { get { return Data.StringValue; } }
        public bool BoolValue { get { return Data.BoolValue; } }
        public IEnumerable<string> Choices { get { return Data.Choices; } }

        public QsysInternalEventsArgs(string type, string name, double data, double position, string sData,
                                      IEnumerable<string> choices)
            : this(new QsysStateData(type, name, data, position, sData, choices))
        {
        }

        public QsysInternalEventsArgs(QsysStateData data)
        {
            _data = data;
        }
    }

    public sealed class DataBoolEventArgs : EventArgs
    {
        private bool _data;
        public bool Data { get { return _data; } }

        public DataBoolEventArgs(bool data)
        {
            _data = data;
        }
    }

    public sealed class CoreEventArgs : EventArgs
    {
        private string _coreId;

        public string CoreId { get { return _coreId; } }

        public CoreEventArgs(string coreId)
        {
            _coreId = coreId;
        }
    }

    public sealed class ComponentControlEventArgs : EventArgs
    {
        private readonly NamedComponentControl _control;

        public NamedComponentControl Control {get { return _control; }}

        public ComponentControlEventArgs(NamedComponentControl control)
        {
            _control = control;
        }
    }

    public sealed class ComponentControlSubscribeEventArgs : EventArgs
    {
        private readonly NamedComponentControl _control;
        private readonly bool _subscribe;

        public NamedComponentControl Control { get { return _control; } }
        public bool Subscribe { get { return _subscribe; } }

        public ComponentControlSubscribeEventArgs(NamedComponentControl control, bool subscribe)
        {
            _control = control;
            _subscribe = subscribe;
        }
    }
}