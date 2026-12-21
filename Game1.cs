using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Maxwell;

public class Game1 : Game
{

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    SpriteFont ui_font;
    
    private Color bg_color = new Color(25, 25, 25); //34
    private Color obj_color = new Color(160, 160, 160);
    private Color defalut_obj_color = new Color(160, 160, 160);
    private Color grid_color = new Color(60, 60, 60);//87
    private Color panel_color = new Color(35, 35, 35);
    private Color window_color = new Color(45, 45, 45);
    private Color selection_color = new Color(52, 122, 194);

    private Color xAxisColor = new Color(150, 60, 75); //red
    private Color zAxisColor = new Color(50, 135, 235); //blue
    private Color yAxisColor = new Color(100, 130, 50);  //green

    private float horiz_gap = 95.0f;

    RasterizerState wireframeState;
    RasterizerState normalState;
    private bool is_wireframe_enabled;

    int w_width;
    int w_height;

    private float padding;

    private Vector3 movement;

    private float aspect_ratio;

    private Matrix _view;
    private Matrix _world;
    private Matrix _projection;

    private BasicEffect _effect;

    private Vector3 cameraPosition;
    private Vector3 cameraTarget;
    private Vector3 cameraUp;

    private Vector3 object_pos;

    private VertexPositionColor[] _axisVertices;

    private KeyboardState keyboardState;

    // mouse
    private MouseState mouseState;
    private MouseState previousMouseState;

    private Texture2D object_icon;

    private Button button_view;
    private Button button_select;
    private Button button_add;

    private Texture2D axis_icon_x;
    private Texture2D axis_icon_y;
    private Texture2D axis_icon_z;

    private TextBox textbox_position_x;
    private TextBox textbox_position_y;
    private TextBox textbox_position_z;

    private TextBox textbox_scale_x;
    private TextBox textbox_scale_y;
    private TextBox textbox_scale_z;

    private TextBox textbox_FOV;

    private TransformationType transform_position;
    private TransformationType transform_scale;

    private float FOV;

    private Panel panel_properties_hierarchy;
    private Texture2D pixel;
    private Panel panel_tool_bar;

    public static bool deselection_allowed;

    private float radius; //distance from target object position (e.g. 0,0,0) to camera position (e.g. 3, 2.5, 3)

    PerspectiveGrid grid;
    

    Cube cube;

    Window window_hierarchy;
    Window window_transform;
    HierarchyWindow entries_hierarchy;
    
    Camera camera;


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        //_graphics.IsFullScreen = false;
        _graphics.PreferredBackBufferWidth = 1600;
        _graphics.PreferredBackBufferHeight = 900;
        _graphics.ApplyChanges();

        deselection_allowed = true;

        wireframeState = new RasterizerState
        {
            FillMode = FillMode.WireFrame,
            CullMode = CullMode.None,

            DepthBias = -0.0005f,
            SlopeScaleDepthBias = -1f

        };

        normalState = new RasterizerState
        {
            //FillMode = FillMode.Solid,
            //CullMode = CullMode.CullCounterClockwiseFace
            CullMode = CullMode.None
        };

        is_wireframe_enabled = false;

        w_width = GraphicsDevice.Viewport.Width;
        w_height = GraphicsDevice.Viewport.Height;
        aspect_ratio = (float)w_width / w_height;

        cameraPosition = new Vector3(4, 4, 4);
        cameraTarget = new Vector3(0.5f, 0.5f, 0.5f);
        cameraUp = new Vector3(0, 1, 0);

        FOV = 45.0f;
        padding = 10.0f;

        movement = Vector3.Zero;

        radius = Vector3.Distance(cameraTarget, cameraPosition);

        previousMouseState = Mouse.GetState();


        grid = new PerspectiveGrid(grid_color);

        camera = new Camera();


        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] {Color.White});

        // scene objects initialization
        cube = new Cube(obj_color);
        //cube.geometry.AddRange()


        //_perspectiveGridVertices = new VertexPositionColor[]

        _axisVertices = new VertexPositionColor[6]
        {
            new VertexPositionColor(new Vector3(-15, -0.01f, 0.5f),  xAxisColor),    // Green
            new VertexPositionColor(new Vector3(15, -0.01f, 0.5f),   xAxisColor),  
            new VertexPositionColor(new Vector3(0.5f, -0.01f, -15),   zAxisColor),    // Red
            new VertexPositionColor(new Vector3(0.5f, -0.01f, 15),    zAxisColor),
            new VertexPositionColor(new Vector3(0.5f, -15, 0.5f),   yAxisColor),    // Blue
            new VertexPositionColor(new Vector3(0.5f, 15, 0.5f),    yAxisColor) 
        };

        _view = Matrix.CreateLookAt
        (
        cameraPosition,
        cameraTarget,
        cameraUp
        );

        //Matrix.CreateOrthographic(w_width, w_height, 0f, 1000f);
        _projection = Matrix.CreatePerspectiveFieldOfView((float)(FOV * (Math.PI / 180)), aspect_ratio, 0.1f, 100.0f);

        _world = Matrix.Identity;

        _effect = new BasicEffect(GraphicsDevice);

        _effect.VertexColorEnabled = true;
        _effect.World = _world;
        _effect.View = _view;
        _effect.Projection = _projection;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        ui_font = Content.Load<SpriteFont>("MainFont");
        //0.825

        //"D:/code/monogame/Maxwell/Content/ui_view.png"
        button_view = new(Content.Load<Texture2D>("ui_view"), new(70, 5), 46, 26, true); //559x319 D:/code/monogame/Maxwell/Content/ui_view.png
        button_select = new(Content.Load<Texture2D>("ui_select"), new(120, 5), 57, 26, true); //687x319 D:/code/monogame/Maxwell/Content/ui_select.png
        button_add = new(Content.Load<Texture2D>("ui_add"), new(182, 5), 41, 26, true); //495x319 D:/code/monogame/Maxwell/Content/ui_add.png

        object_icon = Content.Load<Texture2D>("3d_object_icon"); //D:/code/monogame/Maxwell/Content/3d_object_icon.png

        axis_icon_x = Content.Load<Texture2D>("x_icon"); //D:/code/monogame/Maxwell/Content/x_icon.png
        axis_icon_y = Content.Load<Texture2D>("y_icon");
        axis_icon_z = Content.Load<Texture2D>("z_icon");

        //C:/Users/lev/Documents/GitHub/Maxwell/Content/ui_view.png
        //D:/code/monogame/Maxwell/Content/ui_add.png

        panel_properties_hierarchy = new(pixel, new(1275, 0), 325, w_height, true, panel_color);
        panel_tool_bar = new(pixel, new(0,0), 1275, 35, true, panel_color);

        window_hierarchy = new(pixel, new(panel_properties_hierarchy.local_position.X, panel_properties_hierarchy.local_position.Y), panel_properties_hierarchy.width, 250, true, window_color, padding, "Hierarchy", ui_font);
        entries_hierarchy = new(pixel, new(panel_properties_hierarchy.local_position.X, panel_properties_hierarchy.local_position.Y), panel_properties_hierarchy.width, 250, true, window_color, padding, "Hierarchy", ui_font, object_icon);
        window_transform = new(pixel, new(panel_properties_hierarchy.local_position.X, panel_properties_hierarchy.local_position.Y + (entries_hierarchy.height - padding)), panel_properties_hierarchy.width, 200, true, window_color, padding, "Transform", ui_font);


        textbox_position_x = new(pixel, new(window_transform.local_position.X + (padding*2), 315), 70, 25, true, Color.White, ui_font, axis_icon_x, 0.0f);
        textbox_position_y = new(pixel, new(window_transform.local_position.X + (padding*2), 315), 70, 25, true, Color.White, ui_font, axis_icon_y, horiz_gap);
        textbox_position_z = new(pixel, new(window_transform.local_position.X + (padding*2), 315), 70, 25, true, Color.White, ui_font, axis_icon_z, horiz_gap*2);

        textbox_scale_x = new(pixel, new(window_transform.local_position.X + (padding*2), 365), 70, 25, true, Color.White, ui_font, axis_icon_x, 0.0f);
        textbox_scale_y = new(pixel, new(window_transform.local_position.X + (padding*2), 365), 70, 25, true, Color.White, ui_font, axis_icon_y, horiz_gap);
        textbox_scale_z = new(pixel, new(window_transform.local_position.X + (padding*2), 365), 70, 25, true, Color.White, ui_font, axis_icon_z, horiz_gap*2);
        
        textbox_FOV = new(pixel, new(window_transform.local_position.X + (padding*2), 350), 70, 25, true, Color.White, ui_font, axis_icon_x, 0.0f);

        transform_position = new TransformationType(textbox_position_x, textbox_position_y, textbox_position_z, "Position", ui_font, 0.0f);
        transform_scale = new TransformationType(textbox_scale_x, textbox_scale_y, textbox_scale_z, "Scale", ui_font, 0.0f);
        //create new textboxes variables to fix scale and rotation textboxes problem
        
        entries_hierarchy.AddEntry(cube);

        entries_hierarchy.Update();

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        button_add.OnClick = () => {entries_hierarchy.AddEntry(cube);};

        obj_color = (entries_hierarchy.IsObjectSelected()) ? selection_color : defalut_obj_color;
        cube.ChangeColor(obj_color);

        keyboardState = Keyboard.GetState();
        mouseState = Mouse.GetState();

        cube.objectPosition = new Vector3(transform_position.x_axis_textbox.value, transform_position.y_axis_textbox.value, transform_position.z_axis_textbox.value);
        cube.ChangeScale(transform_scale.x_axis_textbox.value, transform_scale.y_axis_textbox.value, transform_scale.z_axis_textbox.value);

        button_view.Update();
        button_select.Update();
        button_add.Update();

        textbox_FOV.Update();

        transform_position.Update();
        transform_scale.Update();

        transform_scale.Update();


        entries_hierarchy.Update();

        camera.Update(mouseState, mouseState.X, mouseState.Y);
        //FOV = camera.Zoom(FOV);
        cameraPosition = camera.Orbiting(cameraPosition, cameraTarget);
        
        //if(mouseState.LeftButton == ButtonState.Pressed)

        if(Keyboard.GetState().IsKeyDown(Keys.Escape))
            cameraTarget.Z += 0.5f;
            

        is_wireframe_enabled = keyboardState.IsKeyDown(Keys.Tab);

        //_effect.World = Matrix.CreateTranslation(cube.objectPosition);
        
        _view = Matrix.CreateLookAt(cameraPosition, cameraTarget, cameraUp);
        _effect.View = _view;

        _projection = Matrix.CreatePerspectiveFieldOfView((float)(FOV * (Math.PI / 180)), aspect_ratio, 0.1f, 100.0f);
        _effect.Projection = _projection;

        


        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(bg_color);

        GraphicsDevice.DepthStencilState = DepthStencilState.Default; //fixes problem where axis-lines get seen through the cube because of _spriteBatch.Begin and _spriteBatch.End.        
        GraphicsDevice.RasterizerState = normalState;
        //GraphicsDevice.RasterizerState = is_wireframe_enabled ? wireframeState : normalState;
        _effect.VertexColorEnabled = true;
        _effect.DiffuseColor = Vector3.One;
        _effect.World = Matrix.Identity;

        foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            GraphicsDevice.DrawUserPrimitives(PrimitiveType.LineList, _axisVertices, 0, 2); //change 2->3 if I want y-axis to be displayed.
            GraphicsDevice.DrawUserPrimitives(PrimitiveType.LineList, grid._gridVertices, 0, 64);
        }

        _effect.World = Matrix.CreateTranslation(cube.objectPosition);

        GraphicsDevice.RasterizerState = normalState;
        _effect.VertexColorEnabled = true;
        _effect.DiffuseColor = Vector3.One;
        DrawPrimitive();
        
        GraphicsDevice.RasterizerState = wireframeState;
        _effect.VertexColorEnabled = false;
        _effect.DiffuseColor = new Vector3(0.1f);
        DrawPrimitive();

        void DrawPrimitive()
        {
            foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
            {
                pass.Apply();

                GraphicsDevice.DrawUserIndexedPrimitives
                (
                    PrimitiveType.TriangleList,
                    cube._vertices,
                    0,
                    cube._vertices.Length,
                    cube._indices,
                    0,
                    cube._indices.Length / 3
                );   
            }
        }
        

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        
        panel_properties_hierarchy.Draw(_spriteBatch);
        panel_tool_bar.Draw(_spriteBatch);
        window_hierarchy.Draw(_spriteBatch);
        entries_hierarchy.Draw(_spriteBatch);
        window_transform.Draw(_spriteBatch);

        transform_position.Draw(_spriteBatch);
        transform_scale.Draw(_spriteBatch);
        
        button_view.Draw(_spriteBatch);
        button_select.Draw(_spriteBatch);
        button_add.Draw(_spriteBatch);
        

        // X, Y, Z

        
        //_spriteBatch.DrawString(ui_font, $"X", new Vector2(10, 12), xAxisColor);
        _spriteBatch.DrawString(ui_font, $"X", new Vector2(panel_properties_hierarchy.local_position.X - 50.0f, 40.0f), xAxisColor);
        _spriteBatch.DrawString(ui_font, $"Y", new Vector2(panel_properties_hierarchy.local_position.X - 35.0f, 40.0f), yAxisColor);
        _spriteBatch.DrawString(ui_font, $"Z", new Vector2(panel_properties_hierarchy.local_position.X - 20.0f, 40.0f), zAxisColor);
        
        _spriteBatch.DrawString(ui_font, $"Camera Position ({Math.Round(cameraPosition.X, 2)}, {Math.Round(cameraPosition.Y, 2)}, {Math.Round(cameraPosition.Z, 2)})", new Vector2(10, 30), Color.White);
        /*
        _spriteBatch.DrawString(ui_font, $"Cursor Position ({mouseX}, {mouseY})", new Vector2(10, 50), Color.White);
        _spriteBatch.DrawString(ui_font, $"Delta (X:{deltaX}, Y:{deltaY})", new Vector2(10, 70), Color.White);
        _spriteBatch.DrawString(ui_font, $"MMB held: {MMBstatus}", new Vector2(10, 90), Color.White);
        _spriteBatch.DrawString(ui_font, $"phi value: {phi}", new Vector2(10, 110), Color.White);
        */
        _spriteBatch.DrawString(ui_font, $"radius: {camera.radius}", new Vector2(10, 110), Color.White);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}