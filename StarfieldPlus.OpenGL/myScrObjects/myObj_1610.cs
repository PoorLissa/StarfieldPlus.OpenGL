using GLFW;
using static OpenGL.GL;
using System;
using System.Collections.Generic;


/*
    - Warped gravity
*/


namespace my
{
    public class myObj_1610 : myObject
    {
        // Priority
        public static int Priority => 99999910;
		public static System.Type Type => typeof(myObj_1610);

        private bool isAttract;
        private int ttl, ownGravMode;
        private float x, y, dx, dy;
        private float size, A, R, G, B, angle = 0, mass = 1, totalPull;
        private float weightedR, weightedG, weightedB;

        private static int N = 0, n = 0, shape = 0, funcMode = 0, gravMode = 0;
        private static float dimAlpha = 0.05f;

        private static myScreenGradient grad = null;

        // ---------------------------------------------------------------------------------------------------------------

        public myObj_1610()
        {
            if (id != uint.MaxValue)
                generateNew();
        }

        // ---------------------------------------------------------------------------------------------------------------

        // One-time global initialization
        protected override void initGlobal()
        {
            colorPicker = new myColorPicker(gl_Width, gl_Height);
            list = new List<myObject>();

            // Global unmutable constants
            {
                N = 500000;
                n = 7;

                shape = rand.Next(5);
                shape = 0;

                funcMode = rand.Next(2);
                gravMode = rand.Next(3);
            }

            initLocal();
        }

        // ---------------------------------------------------------------------------------------------------------------

        // One-time local initialization
        private void initLocal()
        {
            doClearBuffer = myUtils.randomChance(rand, 99, 100);

            return;
        }

        // ---------------------------------------------------------------------------------------------------------------

        protected override string CollectCurrentInfo(ref int width, ref int height)
        {
            height = 600;

            string str = $"Obj = {Type}\n\n"                  +
                            myUtils.strCountOf(list.Count, N) +
                            $"funcMode : {funcMode}\n"        +
                            $"gravMode : {gravMode}\n"        +
                            $"file: {colorPicker.GetFileName()}"
                ;
            return str;
        }

        // ---------------------------------------------------------------------------------------------------------------

        // 
        protected override void setNextMode()
        {
            initLocal();
        }

        // ---------------------------------------------------------------------------------------------------------------

        protected override void generateNew()
        {
            x = rand.Next(gl_Width);
            y = rand.Next(gl_Height);
            dx = dy = 0;

            if (id < n)
            {
                if (true)
                {
                    float[] arrX = { gl_x0 - 1000, gl_x0 - 500, gl_x0, gl_x0 + 500, gl_x0 + 1000,       gl_x0,       gl_x0,     8,     9,     0 };
                    float[] arrY = {        gl_y0,       gl_y0, gl_y0,       gl_y0,        gl_y0, gl_y0 - 500, gl_y0 + 500, gl_y0, gl_y0, gl_y0 };

                    x = arrX[id];
                    y = arrY[id];
                }

                size = 2;
                mass = 1000;
                A = R = G = B = 1;

                R = myUtils.randFloat(rand);
                G = myUtils.randFloat(rand);
                B = myUtils.randFloat(rand);

                ttl = 10000 + rand.Next(12345);

                isAttract = myUtils.randomChance(rand, 4, 5);

                switch (gravMode)
                {
                    case 0: ownGravMode = 0; break;
                    case 1: ownGravMode = 1; break;
                    case 2: ownGravMode = rand.Next(2); break;
                }
            }
            else
            {
                size = 0.5f;
                mass = 1;

                mass = 1 + rand.Next(3);

                colorPicker.getColor(x, y, ref R, ref G, ref B);
                A = 0.25f;
                A = 0.1f;
                ttl = 3;

                y = myUtils.randomChance(rand, 1, 2)
                    ? gl_y0 - 200
                    : gl_y0 + 400;
            }

            return;
        }

        // ---------------------------------------------------------------------------------------------------------------

        protected override void Move()
        {
            //System.Diagnostics.Trace.WriteLine($"max dist = {max_dist}");

            x += dx;
            y += dy;

            if (id < n)
            {
                //if (ttl % 2 == 0)
                {
                    // Runs concurrently on multiple threads
                    System.Threading.Tasks.Parallel.For(n, list.Count, i =>
                    {
                        switch (ownGravMode)
                        {
                            case 0: func1(i); break;
                            case 1: func2(i); break;
                        }
                    });
                }

                if (--ttl == 0)
                    generateNew();
            }
        }

        // ---------------------------------------------------------------------------------------------------------------

        protected override void Show()
        {
            float size2x = size * 2;

            myPrimitive._RectangleInst.setInstanceCoords(x - size, y - size, size2x, size2x);
            myPrimitive._RectangleInst.setInstanceColor(R, G, B, A);
            myPrimitive._RectangleInst.setInstanceAngle(angle);
        }

        // ---------------------------------------------------------------------------------------------------------------

        protected override void Process(Window window)
        {
            initShapes();

            while (list.Count < N)
                list.Add(new myObj_1610());

            clearScreenSetup(doClearBuffer, 0.1f);

            while (!Glfw.WindowShouldClose(window))
            {
                int Count = list.Count;

                processInput(window);

                // Swap fore/back framebuffers, and poll for operating system events.
                Glfw.SwapBuffers(window);
                Glfw.PollEvents();

                // Dim screen
                {
                    if (doClearBuffer)
                    {
                        glClear(GL_COLOR_BUFFER_BIT);
                        grad.Draw();
                    }
                    else
                    {
                        dimScreen(dimAlpha);
                    }
                }

                // Render Frame
                {
                    inst.ResetBuffer();

                    for (int i = 0; i != Count; i++)
                    {
                        var obj = list[i] as myObj_1610;

                        obj.Show();
                        obj.Move();
                    }

                    //glBlendFunc(GL_SRC_ALPHA, GL_ONE);      // Additive blending
                    //glBlendColor(0.1f, 0.1f, 0.1f, 0.01f);
                    //glBlendFunc(GL_DST_COLOR, GL_ONE_MINUS_CONSTANT_COLOR);

                    // Tell the fragment shader to do nothing with the existing instance opacity:
                    inst.SetColorA(0);
                    inst.Draw(false);
                }
            }

            return;
        }

        // ---------------------------------------------------------------------------------------------------------------

        private void initShapes()
        {
            myPrimitive.init_ScrDimmer();
            base.initShapes(shape, N, 0);

            grad = new myScreenGradient();
            grad.SetRandomColors(rand, 0.2f);
        }

        // ---------------------------------------------------------------------------------------------------------------

        private void func1(int i)
        {
            var obj = list[i] as myObj_1610;

            float G = 0.00001f;
            float dX = obj.x - x;
            float dY = obj.y - y;
            float dist2 = (dX * dX + dY * dY) + 1e-4f;

            if (dist2 > 0)
            {
                float dist_inv = 1.0f / (float)Math.Sqrt(dist2);
                float F = G * (obj.mass * mass) * dist_inv * (isAttract ? -1 : +1);

                obj.dx += F * dX;
                obj.dy += F * dY;

                // set color
                if (true)
                {
                    if (id == 0)
                    {
                        obj.weightedR = obj.weightedG = obj.weightedB = obj.totalPull = 0;
                    }

                    obj.weightedR += R * dist_inv;
                    obj.weightedG += G * dist_inv;
                    obj.weightedB += B * dist_inv;

                    obj.totalPull += dist_inv;

                    if (id == n - 1)
                    {
                        if (obj.totalPull > 0)
                        {
                            float invTotalPull = 1.0f / obj.totalPull;

                            float targetR = obj.weightedR * invTotalPull;
                            float targetG = obj.weightedG * invTotalPull;
                            float targetB = obj.weightedB * invTotalPull;

                            float colorAbsorptionRate = 100000.0f;
                            float blend = colorAbsorptionRate * obj.totalPull;

                            if (blend < 0.0f) blend = 0.0f;
                            if (blend > 1.0f) blend = 1.0f;

                            obj.R += (targetR - obj.R) * blend;
                            obj.G += (targetG - obj.G) * blend;
                            obj.B += (targetB - obj.B) * blend;
                        }
                    }
                }
            }
        }

        // ---------------------------------------------------------------------------------------------------------------

        private void func2(int i)
        {
            var obj = list[i] as myObj_1610;

            float G = 0.01f;
            float dX = obj.x - x;
            float dY = obj.y - y;
            float dist2 = (dX * dX + dY * dY) + 1e-4f;

#if false
            {
                float invDist = 1.0f / (float)Math.Sqrt(dist2);
                float invDist3 = invDist * invDist * invDist;

                float scale = 1.0f * invDist3;

                // Acceleration = Force / mass, so each body's own mass cancels out
                float accelA = scale * mass * (-1);

                // Pull 'a' toward 'b'
                obj.dx += dX * accelA;
                obj.dy += dY * accelA;
#endif

            float dist2_inv = 1.0f / dist2;
            float F = G * (obj.mass * mass) * dist2_inv * (isAttract ? -1 : +1);

            obj.dx += F * dX;
            obj.dy += F * dY;

            // set color
            if (true)
            {
                if (id == 0)
                {
                    obj.weightedR = obj.weightedG = obj.weightedB = obj.totalPull = 0;
                }

                obj.weightedR += R * dist2_inv;
                obj.weightedG += G * dist2_inv;
                obj.weightedB += B * dist2_inv;

                obj.totalPull += dist2_inv;

                if (id == n - 1)
                {
                    if (obj.totalPull > 0)
                    {
                        float invTotalPull = 1.0f / obj.totalPull;

                        float targetR = obj.weightedR * invTotalPull;
                        float targetG = obj.weightedG * invTotalPull;
                        float targetB = obj.weightedB * invTotalPull;

                        float colorAbsorptionRate = 100000.0f;
                        float blend = colorAbsorptionRate * obj.totalPull;

                        if (blend < 0.0f) blend = 0.0f;
                        if (blend > 1.0f) blend = 1.0f;

                        obj.R += (targetR - obj.R) * blend;
                        obj.G += (targetG - obj.G) * blend;
                        obj.B += (targetB - obj.B) * blend;
                    }
                }
            }
        }

        // ---------------------------------------------------------------------------------------------------------------

    }
};
