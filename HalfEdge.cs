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

public class HVertex
{
    Vector3 position;
    HEdge h; //random half edge coming out
}

public class HEdge
{
    // going counter-clockwise
    HEdge pair;
    HEdge next;
    HEdge prev;
    HVertex tip; 
    HFace face;
}

public class HFace
{
    HEdge h;
}