namespace VthlLibrary.Vcon
{
    public class StringInputEventArgs : EventArgs
    {
        public string StringInput { get; private set; }

        public StringInputEventArgs(string stringInput)
        {
            StringInput = stringInput;
        }
    }
}
