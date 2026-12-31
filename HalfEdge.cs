using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Maxwell;

/*
INVARIANTS:
    h.pair.pair = h
    h.next.prev = h
    h.prev.next = h
    h.next.face = h.face
    h.tip == h.next.prev.tip
    and, a;; half edges belonging to a face must form a closed cycle.
*/

public class HVertex
{
    public Vector3 Position {get; set;}
    public HEdge OutgoingEdge {get; set;} // AKA h
}

public class HEdge
{
    // going counter-clockwise
    public HEdge Pair {get; set;}
    public HEdge Next {get; set;}
    public HEdge Prev {get; set;}
    public HVertex Tip {get; set;} // AKA destination vertex 
    public HFace Face {get; set;}
}

public class HFace
{
    public HEdge OutgoingEdge {get; set;}
}