using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cubo
{
    public partial class Form1 : Form
    {
        // 8 vértices de um cubo de lado 2 centrado em (0, 0, 0)
        private readonly float[,] verticesOriginais =
        {
            { -1, -1, -1 }, // 0
            {  1, -1, -1 }, // 1
            {  1,  1, -1 }, // 2
            { -1,  1, -1 }, // 3
            { -1, -1,  1 }, // 4
            {  1, -1,  1 }, // 5
            {  1,  1,  1 }, // 6
            { -1,  1,  1 }  // 7
        };

        // 12 arestas ligando pares de índices de vértices
        private readonly int[,] arestas =
        {
            { 0, 1 }, { 1, 2 }, { 2, 3 }, { 3, 0 }, // face de trás
            { 4, 5 }, { 5, 6 }, { 6, 7 }, { 7, 4 }, // face da frente
            { 0, 4 }, { 1, 5 }, { 2, 6 }, { 3, 7 }  // ligações entre faces
        };

        // Parâmetros controlados pelo teclado
        private float anguloX = 0.4f;
        private float anguloY = 0.6f;
        private float tx = 0f;
        private float ty = 0f;
        private float tz = 0f;

        private readonly System.Windows.Forms.Timer timer;

        public Form1()
        {
            this.Text = "Cubo 3D - Álgebra Linear com Matrizes";
            this.ClientSize = new Size(900, 650);
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(20, 24, 30);

            this.KeyDown += OnKeyPress; //Ao apertar teclas aciona função OnKeyPress
            this.Paint += OnPaint; //Ao Desenhar a tela aciona a função OnPaint

            timer = new System.Windows.Forms.Timer { Interval = 16 };
            timer.Tick += (s, e) => this.Invalidate();
            timer.Start();
        }

        private void OnKeyPress(object? sender, KeyEventArgs e)
        {
            float passoRotacao = 0.08f;
            float passoTranslacao = 0.15f;

            // Setas: giram e inclinam o cubo (e Ctrl + Setas transladam em X e Y)
            if (e.Control)
            {
                if (e.KeyCode == Keys.Left) 
                    tx -= passoTranslacao;
                if (e.KeyCode == Keys.Right) 
                    tx += passoTranslacao;
                if (e.KeyCode == Keys.Up) 
                    ty += passoTranslacao;
                if (e.KeyCode == Keys.Down) 
                    ty -= passoTranslacao;
            }
            else
            {
                if (e.KeyCode == Keys.Left) 
                    anguloY -= passoRotacao;
                if (e.KeyCode == Keys.Right) 
                    anguloY += passoRotacao;
                if (e.KeyCode == Keys.Up) 
                    anguloX -= passoRotacao;
                if (e.KeyCode == Keys.Down) 
                    anguloX += passoRotacao;
            }

            // W / S movem em Z (aproxima / afasta)
            if (e.KeyCode == Keys.W) 
                tz += passoTranslacao;
            if (e.KeyCode == Keys.S) 
                tz -= passoTranslacao;

            // R reseta posição e rotação
            if (e.KeyCode == Keys.R)
            {
                anguloX = 0.4f;
                anguloY = 0.6f;
                tx = ty = tz = 0f;
            }
        }

        // Matriz 3x3 de rotação em Y aplicada ao vetor (x, y, z)
        private (float x, float y, float z) RotacionarY(float x, float y, float z, float a)
        {
            float cos = (float)Math.Cos(a);
            float sin = (float)Math.Sin(a);

            float nx = x * cos + z * sin;
            float nz = -x * sin + z * cos;
            return (nx, y, nz);
        }

        // Matriz 3x3 de rotação em X aplicada ao vetor (x, y, z)
        private (float x, float y, float z) RotacionarX(float x, float y, float z, float a)
        {
            float cos = (float)Math.Cos(a);
            float sin = (float)Math.Sin(a);

            float ny = y * cos - z * sin;
            float nz = y * sin + z * cos;
            return (x, ny, nz);
        }

        // Projeção perspectiva simples de 3D (x, y, z) para 2D na tela
        private PointF ProjetarParaTela(float x, float y, float z)
        {
            float distanciaCamera = 5.0f;
            float profundidade = z + distanciaCamera;
            if (profundidade < 0.2f) profundidade = 0.2f;

            float escalaFoco = 420.0f;
            float fator = escalaFoco / profundidade;

            float sx = (this.ClientSize.Width / 2f) + x * fator;
            float sy = (this.ClientSize.Height / 2f) - y * fator;
            return new PointF(sx, sy);
        }

        private void OnPaint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            PointF[] pontos2D = new PointF[8];

            for (int i = 0; i < 8; i++)
            {
                float x = verticesOriginais[i, 0];
                float y = verticesOriginais[i, 1];
                float z = verticesOriginais[i, 2];

                // 1. Rotaciona em Y, depois em X
                (x, y, z) = RotacionarY(x, y, z, anguloY);
                (x, y, z) = RotacionarX(x, y, z, anguloX);

                // 2. Translada no espaço 3D
                x += tx;
                y += ty;
                z += tz;

                // 3. Projeta para coordenadas 2D da janela
                pontos2D[i] = ProjetarParaTela(x, y, z);
            }

            using Pen caneta = new Pen(Color.Cyan, 2.5f);
            for (int i = 0; i < arestas.GetLength(0); i++)
            {
                int a = arestas[i, 0];
                int b = arestas[i, 1];
                g.DrawLine(caneta, pontos2D[a], pontos2D[b]);
            }

            using Font fonte = new Font("Consolas", 10);
            string hud = $"Setas: Girar/Inclinar | Ctrl+Setas: Mover X/Y | W/S: Mover Z | R: Reset\n" +
                         $"AngX={anguloX:F2}, AngY={anguloY:F2} | Trans=({tx:F2}, {ty:F2}, {tz:F2})";
            g.DrawString(hud, fonte, Brushes.LightGray, 12, 12);
        }
    }
}
