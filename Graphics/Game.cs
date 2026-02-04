using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace Graphics;

public class Game: GameWindow
{
    // Identificador de onde os vertices estarão a residir na placa de vídeo
    private int _vertexBufferHandle;
    
    // União de todas as shaders em uma shader só
    private int _shaderProgramHandle;

    
    private int _vertexArrayHandle;

    private int _indexBufferHandle;
    public Game(int width = 1280, int height = 768 ,String title = "Window")
        : base(GameWindowSettings.Default,
            new NativeWindowSettings()
            {
                Title = title,
                ClientSize = new Vector2i(width, height),
                WindowBorder = WindowBorder.Fixed,
                StartVisible = false,
                StartFocused = true,
                API = ContextAPI.OpenGL,
                APIVersion = new Version(3, 3)
            })
    {
        CenterWindow();
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
    }

    protected override void OnLoad()
    {
        IsVisible = true;
        GL.ClearColor(Color4.Black);

        float[] vertices = new float[]
        {    
            //Primeiros 3 = posição, ultimos 4 = Cor
            -0.5f, 0.5f, 0f,     1f, 0f , 0f, 1f, // vertice 0
            0.5f, 0.5f, 0.0f,    0f, 1f , 0f, 1f,// vertice 1
            0.5f, -0.5f, 0.0f,   0f, 0f , 1f, 1f,// vertice 2
            -0.5f, -0.5f, 0.0f,  1f, 1f , 0f, 1f,// vertice 3
        };
        int[] indices = new int[]
        {
            0,1,2,0,2,3
        };
        //Gera o vertex buffer
        _vertexBufferHandle = GL.GenBuffer();
        
        //Vincula o vertex buffer, o primeiro parametro identifica o que queremos(Um vetor de buffers) e o segundo identifica o buffer que será utilizado
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferHandle);


        //Envia os dados para a placa de vídeo
        GL.BufferData(BufferTarget.ArrayBuffer,vertices.Length * sizeof(float),vertices,BufferUsage.StaticDraw);
        // Ao vincular o buffer a 0, significa que nenhum buffer será utilizado, servindo basicamente para desvincular
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        
        _indexBufferHandle = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _indexBufferHandle);
        GL.BufferData(BufferTarget.ElementArrayBuffer,indices.Length*sizeof(int),indices,BufferUsage.StaticDraw);
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
        
        
        
        _vertexArrayHandle = GL.GenVertexArray();
        GL.BindVertexArray(_vertexArrayHandle);
        
        //Define onde estão os vertices que iremos desenhar na tela
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferHandle);
        //Definir o que receber esse buffer, em qual formato eles estão, nesse caso, serão as posições (um vetor de floats)
        GL.VertexAttribPointer(0,3, VertexAttribPointerType.Float,false, 7* sizeof(float),0);
        GL.VertexAttribPointer(1,4,VertexAttribPointerType.Float,false,7*sizeof(float),3*sizeof(float));
        
        GL.EnableVertexAttribArray(0);
        GL.EnableVertexAttribArray(1);
        
        GL.BindVertexArray(0);
        
        //Shader do OpenGL são escritos em GLSL

        // Vértice Shader → Controle sobre como cada vertice será transformado no OpenGL
        String vertexShaderCode = @"
        #version 330 core

        layout (location = 0) in vec3 aPosition;
        layout (location = 1) in vec4 aColor;

        out vec4 vColor;

        void main()
        {
            vColor = aColor;
            gl_Position = vec4(aPosition, 1.0);
        }
        ";
        // Píxel Shader → Controle sobre como cada píxel será exibido na tela
        String pixelShaderCode =
            @"
            #version 330 core
            
            in vec4 vColor;            

            out vec4 outputColor;

            void main()
            {
                outputColor = vColor;
            }
            ";
        int vertexShaderHandle = GL.CreateShader(ShaderType.VertexShader);
        //Identifica o código fonte da Shader
        GL.ShaderSource(vertexShaderHandle, vertexShaderCode);
        GL.CompileShader(vertexShaderHandle);
        
        // PixelShader = FragmentShader
        int pixelShaderHandle = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(pixelShaderHandle, pixelShaderCode);
        GL.CompileShader(pixelShaderHandle);
        
        _shaderProgramHandle = GL.CreateProgram();
        
        //Anexando as shaders ao programa
        GL.AttachShader(_shaderProgramHandle, vertexShaderHandle);
        GL.AttachShader(_shaderProgramHandle, pixelShaderHandle);
        
        GL.LinkProgram(_shaderProgramHandle);
        
        //Desanexa as shaders que não serão usadas novamente 
        GL.DetachShader(_shaderProgramHandle, vertexShaderHandle);
        GL.DetachShader(_shaderProgramHandle, pixelShaderHandle);

        //Apaga as shaders
        GL.DeleteShader(vertexShaderHandle);
        GL.DeleteShader(pixelShaderHandle);
        base.OnLoad();
    }

    protected override void OnUnload()
    {
        //Ao finalizar o programa, libera os recursos
        GL.BindVertexArray(0);
        GL.DeleteVertexArray(_vertexArrayHandle);
        
        GL.BindBuffer(BufferTarget.ArrayBuffer,0);
        GL.DeleteBuffer(_indexBufferHandle);
        
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        GL.DeleteBuffer(_vertexBufferHandle);
        
        GL.UseProgram(0);
        GL.DeleteProgram(_shaderProgramHandle);
        base.OnUnload();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        // Garantir que, ao redimensionar a janela, a viewport sempre seja das mesmas dimensões
        GL.Viewport(0,0,e.Width, e.Height);
        base.OnResize(e);
    }

    override protected void OnRenderFrame(FrameEventArgs args)
    {
        GL.Clear(ClearBufferMask.ColorBufferBit);
        //Define a shader que iremos usar
        GL.UseProgram(_shaderProgramHandle);
        
        GL.BindVertexArray(_vertexArrayHandle);
        
        GL.BindBuffer(BufferTarget.ElementArrayBuffer,_indexBufferHandle);
        
        GL.DrawElements(PrimitiveType.Triangles,6,DrawElementsType.UnsignedInt,0);
        Context.SwapBuffers();
        base.OnRenderFrame(args);
    }
}