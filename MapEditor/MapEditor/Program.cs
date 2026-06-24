using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MapEditor
{
    class Tile
    {
        public Vector SpriteIndex;
        public bool Solid;
        public Sprite Sample;
        public static Vector Size = new Vector(32, 32);
    }
    class Editor : FormGameEngine
    {
        Sprite sprite;
        ButtonUI loadSprite;
        ButtonUI select;
        ButtonUI load;
        ButtonUI editor;
        ButtonUI createMap;
        ButtonUI exportMap;
        ButtonUI create;
        ButtonUI export;
        ButtonUI importMap;
        ButtonUI import;
        InputUI exportFile;
        InputUI widthMap;
        InputUI heightMap;
        InputUI widthTile;
        InputUI heightTile;
        InputUI filepath;
        InputUI importFile;
        Vector editorSize;
        Tile[] map;
        Vector mapSize;
        Vector offsetEditor;
        Vector offsetSelect;
        float zoomEditor;
        float zoomSelect;
        int state;
        Tile pick;
        public override void OnUserCreate()
        {
            AppName = "Map Editor";

            editorSize = new Vector(ScreenWidth() - 140, ScreenHeight());

            editor = new ButtonUI(ScreenWidth() - 120, 20, 100, 30, "Editor");
            select = new ButtonUI(ScreenWidth() - 120, 60, 100, 30, "Select");
            loadSprite = new ButtonUI(ScreenWidth() - 120, 100, 100, 30, "Load Sprite");
            createMap = new ButtonUI(ScreenWidth() - 120, 140, 100, 30, "Create Map");
            exportMap = new ButtonUI(ScreenWidth() - 120, 180, 100, 30, "Export Map");
            importMap = new ButtonUI(ScreenWidth() - 120, 220, 100, 30, "Import Map");

            load = new ButtonUI(30, ScreenHeight() / 2 + 10, 80, 30, "Load");
            filepath = new InputUI(30, ScreenHeight() / 2 - 30, editorSize.ix - 60, 30);

            widthMap = new InputUI(editorSize.ix / 2 - 125, ScreenHeight() / 2 - 100, 100, 30);
            heightMap = new InputUI(editorSize.ix / 2 + 25, ScreenHeight() / 2 - 100, 100, 30);
            widthTile = new InputUI(editorSize.ix / 2 - 125, ScreenHeight() / 2, 100, 30);
            heightTile = new InputUI(editorSize.ix / 2 + 25, ScreenHeight() / 2, 100, 30);
            create = new ButtonUI(editorSize.ix / 2 - 40, ScreenHeight() / 2 + 100, 80, 30, "Create");

            export = new ButtonUI(30, ScreenHeight() / 2 + 10, 80, 30, "Export");
            exportFile = new InputUI(30, ScreenHeight() / 2 - 30, editorSize.ix - 60, 30);

            import = new ButtonUI(30, ScreenHeight() / 2 + 10, 80, 30, "Import");
            importFile = new InputUI(30, ScreenHeight() / 2 - 30, editorSize.ix - 60, 30);

            widthTile.value = heightTile.value = "32";

            offsetEditor = new Vector(-2, -2);
            zoomEditor = 1f;

            offsetSelect = new Vector(-2, -2);
            zoomSelect = 1f;

            filepath.value = "../../";
            importFile.value = "../../";
        }

        public override void OnUserUpdate(float fElapsedTime)
        {
            Clear(Pixel.Black);
            if (state == 0)
            {
                if (map != null)
                {
                    if (ScreenMousePos().InsideBounds(0, 0, editorSize))
                    {
                        if (Input.KeyHeld(MouseButtons.Middle))
                            offsetEditor -= ChangeInScreenMouse() / zoomEditor;

                        Vector mbz = ScreenToWorld(ScreenMousePos(), offsetEditor, zoomEditor);
                        if (Input.WheelScrollUp()) zoomEditor += 5f * zoomEditor * fElapsedTime;
                        if (Input.WheelScrollDown()) zoomEditor -= 5f * zoomEditor * fElapsedTime;
                        Vector maz = ScreenToWorld(ScreenMousePos(), offsetEditor, zoomEditor);
                        offsetEditor += mbz - maz;
                    }

                    for (int y = 0; y < mapSize.iy; y++)
                    {
                        for (int x = 0; x < mapSize.ix; x++)
                        {
                            if (map[y * mapSize.ix + x] != null)
                            {
                                Tile tile = map[y * mapSize.ix + x];
                                if (tile.Sample != null)
                                {
                                    DrawResizedSprite(tile.Sample, WorldToScreen(new Vector(x, y) * Tile.Size, offsetEditor, zoomEditor).CeilVals(), (Tile.Size * zoomEditor).CeilVals());
                                }
                                if (tile.Solid)
                                {
                                    DrawRectangle(WorldToScreen(new Vector(x, y) * Tile.Size, offsetEditor, zoomEditor).CeilVals(), (Tile.Size * zoomEditor - new Vector(2, 2)).CeilVals(), Pixel.Yellow);
                                }
                            }
                        }
                    }

                    DrawRectangle((WorldToScreen(Vector.Zero, offsetEditor, zoomEditor) - new Vector(1, 1)).CeilVals(), (mapSize * Tile.Size * zoomEditor + new Vector(1, 1)).CeilVals(), Pixel.Red);

                    if (ScreenMousePos().InsideBounds(WorldToScreen(Vector.Zero, offsetEditor, zoomEditor), WorldToScreen(mapSize * Tile.Size - new Vector(1, 1), offsetEditor, zoomEditor)))
                    {
                        Vector wm = (ScreenToWorld(ScreenMousePos(), offsetEditor, zoomEditor) / Tile.Size).IntVals();
                        DrawRectangle(WorldToScreen(wm * Tile.Size, offsetEditor, zoomEditor).CeilVals(), (Tile.Size * zoomEditor).CeilVals(), Pixel.Red);
                        DrawString(10, 10, $"<{wm.ix}, {wm.iy}>", Pixel.White);
                        if (Input.KeyPressed(MouseButtons.Left))
                        {
                            if (pick != null)
                            {
                                map[wm.iy * mapSize.ix + wm.ix] = new Tile()
                                {
                                    SpriteIndex = pick.SpriteIndex.Clone(),
                                    Sample = pick.Sample.Clone()
                                };
                            }
                        }
                        if (Input.KeyHeld(Keys.ShiftKey) && Input.KeyHeld(MouseButtons.Left))
                        {
                            if (pick != null)
                            {
                                map[wm.iy * mapSize.ix + wm.ix] = new Tile()
                                {
                                    SpriteIndex = pick.SpriteIndex.Clone(),
                                    Sample = pick.Sample.Clone()
                                };
                            }
                        }
                        if (Input.KeyPressed(MouseButtons.Right))
                        {
                            if (map[wm.iy * mapSize.ix + wm.ix] != null)
                            {
                                pick = new Tile();
                                pick.Sample = map[wm.iy * mapSize.ix + wm.ix].Sample.Clone();
                                pick.Solid = map[wm.iy * mapSize.ix + wm.ix].Solid;
                                pick.SpriteIndex = map[wm.iy * mapSize.ix + wm.ix].SpriteIndex.Clone();
                            }
                        }
                        if (Input.KeyPressed(Keys.S))
                        {
                            if (map[wm.iy * mapSize.ix + wm.ix] != null)
                            {
                                map[wm.iy * mapSize.ix + wm.ix].Solid = !map[wm.iy * mapSize.ix + wm.ix].Solid;
                            }
                        }
                    }
                }
                else
                    DrawString(10, 10, "No map created", Pixel.White);

                RenderUI();

                if (pick != null)
                {
                    DrawResizedSprite(pick.Sample, ScreenWidth() - 120, ScreenHeight() - 120, 100, 100);
                }

                ButtonEvents();
            }
            else if (state == 1)
            {
                DrawString(filepath.pos.ix, filepath.pos.iy - 10, "File Path", Pixel.White);
                filepath.Render(this);
                load.Render(this);

                RenderUI();

                ButtonEvents();

                if (load.clicked)
                {
                    try
                    {
                        sprite = new Sprite(filepath.value);
                        Console.WriteLine($"\"{filepath.value}\" loaded successfully");

                        offsetSelect = new Vector(-2, -2);
                        zoomSelect = 1f;
                        state = 2;
                    }
                    catch
                    {
                        Console.WriteLine($"\"{filepath.value}\" could not be loaded");
                    }
                }
            }
            else if (state == 2)
            {
                if (sprite != null)
                {
                    if (ScreenMousePos().InsideBounds(0, 0, editorSize))
                    {
                        if (Input.KeyHeld(MouseButtons.Middle))
                            offsetSelect -= ChangeInScreenMouse() / zoomSelect;

                        Vector mbz = ScreenToWorld(ScreenMousePos(), offsetSelect, zoomSelect);
                        if (Input.WheelScrollUp()) zoomSelect += 5f * zoomSelect * fElapsedTime;
                        if (Input.WheelScrollDown()) zoomSelect -= 5f * zoomSelect * fElapsedTime;
                        Vector maz = ScreenToWorld(ScreenMousePos(), offsetSelect, zoomSelect);
                        offsetSelect += mbz - maz;
                    }

                    DrawResizedSprite(sprite, WorldToScreen(Vector.Zero, offsetSelect, zoomSelect), sprite.Bounds * zoomSelect);
                    DrawRectangle((WorldToScreen(Vector.Zero, offsetSelect, zoomSelect) - new Vector(1, 1)).CeilVals(), (sprite.Bounds * zoomSelect + new Vector(1, 1)).CeilVals(), Pixel.Red);

                    if (ScreenMousePos().InsideBounds(WorldToScreen(Vector.Zero, offsetSelect, zoomSelect), WorldToScreen(sprite.Bounds - new Vector(1, 1), offsetSelect, zoomSelect)))
                    {
                        Vector wm = (ScreenToWorld(ScreenMousePos(), offsetSelect, zoomSelect) / Tile.Size).IntVals();
                        DrawRectangle(WorldToScreen(wm * Tile.Size, offsetSelect, zoomSelect).CeilVals(), (Tile.Size * zoomSelect).CeilVals(), Pixel.Red);
                        if (Input.KeyPressed(MouseButtons.Left))
                        {
                            pick = new Tile();
                            pick.SpriteIndex = wm;
                            pick.Sample = sprite.PartialSprite(wm * Tile.Size, Tile.Size);
                            state = 0;
                        }
                    }
                }
                else
                    DrawString(10, 10, "No sprite loaded", Pixel.White);

                RenderUI();

                ButtonEvents();
            }
            else if (state == 3)
            {
                DrawString(widthMap.pos.ix, widthMap.pos.iy - 10, "Map Width", Pixel.White);
                widthMap.Render(this);
                DrawString(heightMap.pos.ix, heightMap.pos.iy - 10, "Map Height", Pixel.White);
                heightMap.Render(this);

                DrawString(widthTile.pos.ix, widthTile.pos.iy - 10, "Tile Width", Pixel.White);
                widthTile.Render(this);
                DrawString(heightTile.pos.ix, heightTile.pos.iy - 10, "Tile Height", Pixel.White);
                heightTile.Render(this);

                create.Render(this);

                RenderUI();

                ButtonEvents();

                if (create.clicked)
                {
                    try
                    {
                        int mw = int.Parse(widthMap.value);
                        int mh = int.Parse(heightMap.value);

                        int tw = int.Parse(widthTile.value);
                        int th = int.Parse(heightTile.value);

                        Tile.Size = new Vector(tw, th);

                        map = new Tile[mw * mh];
                        mapSize = new Vector(mw, mh);

                        offsetEditor = new Vector(-2, -2);
                        zoomEditor = 1f;
                        state = 0;
                    }
                    catch
                    {
                        Console.WriteLine("Invalid values for map creation");
                    }
                }
            }
            else if (state == 4)
            {
                DrawString(exportFile.pos.ix, exportFile.pos.iy - 10, "File Name", Pixel.White);
                exportFile.Render(this);
                export.Render(this);

                RenderUI();

                ButtonEvents();

                if (export.clicked)
                {
                    if (map != null)
                        ExprotMap(exportFile.value);
                    else
                        Console.WriteLine("No map to be exported");
                }
            }
            else if (state == 5)
            {
                DrawString(importFile.pos.ix, importFile.pos.iy - 10, "File Name", Pixel.White);
                importFile.Render(this);
                import.Render(this);

                RenderUI();

                ButtonEvents();

                if (import.clicked)
                    ImportMap(importFile.value);
            }
        }

        public void RenderUI()
        {
            DrawRectangle(0, 0, editorSize.ix - 1, editorSize.iy - 1, Pixel.Grey);
            FillRectangle(editorSize.ix, 0, ScreenWidth() - editorSize.ix, ScreenHeight(), Pixel.Black);
            loadSprite.Render(this);
            select.Render(this);
            editor.Render(this);
            createMap.Render(this);
            exportMap.Render(this);
            importMap.Render(this);
        }

        public void ButtonEvents()
        {
            if (editor.clicked)
                state = 0;
            if (loadSprite.clicked)
                state = 1;
            if (select.clicked)
                state = 2;
            if (createMap.clicked)
                state = 3;
            if (exportMap.clicked)
                state = 4;
            if (importMap.clicked)
                state = 5;
        }

        private void ExprotMap(string filename)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(mapSize.ix + " " + mapSize.iy + " ");
            sb.Append(Tile.Size.ix + " " + Tile.Size.iy + " ");
            for (int i = 0; i < map.Length; i++)
            {
                if (map[i] != null)
                    sb.Append(map[i].SpriteIndex.ix + " " + map[i].SpriteIndex.iy + " " + map[i].Solid + " ");
                else
                    sb.Append("0 0 false ");
            }
            try
            {
                File.WriteAllText($"../../{filename}.txt", sb.ToString());
                Console.WriteLine($"{filename} exported successfully");
            }
            catch
            {
                Console.WriteLine($"{filename} failed to export");
            }
        }

        public void ImportMap(string filepath)
        {
            if (sprite == null)
            {
                Console.WriteLine("No sprite loaded in order to import");
                return;
            }

            try
            {
                FileRead.ProcessFile(filepath);
                int mw = FileRead.GetNextAsValue();
                int mh = FileRead.GetNextAsValue();
                int tw = FileRead.GetNextAsValue();
                int th = FileRead.GetNextAsValue();

                Tile.Size = new Vector(tw, th);
                mapSize = new Vector(mw, mh);

                map = new Tile[mw * mh];
                for (int i = 0; i < map.Length; i++)
                {
                    map[i] = new Tile();
                    int sx = FileRead.GetNextAsValue();
                    int sy = FileRead.GetNextAsValue();
                    bool solid = FileRead.GetNextAsValue();
                    map[i].SpriteIndex = new Vector(sx, sy);
                    map[i].Solid = solid;
                    map[i].Sample = sprite.PartialSprite(map[i].SpriteIndex * Tile.Size, Tile.Size);
                }

                offsetEditor = new Vector(-2, -2);
                zoomEditor = 1f;
                state = 0;
            }
            catch
            {
                Console.WriteLine("File could not be imported");
            }
        }

        public Vector WorldToScreen(Vector v, Vector offset, float zoom)
        {
            return (v - offset) * zoom;
        }

        public Vector ScreenToWorld(Vector v, Vector offset, float zoom)
        {
            return v / zoom + offset;
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            Editor editor = new Editor();
            editor.Construct(600, 400, 2, 2);
        }
    }
}
