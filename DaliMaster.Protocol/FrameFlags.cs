namespace DaliMaster.Protocol;

[Flags]
public enum FrameFlags : byte
{
    None     = 0,
    Response = 1 << 0,  
    Event    = 1 << 1,  
    Error    = 1 << 2,  
}
