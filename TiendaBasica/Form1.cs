using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace TiendaBasica
{
    public class Form1 : Form
    {
        Panel pantalla;
        Button botonInicio, botonProductos, botonCarrito, botonAdmin, botonLogin, botonCerrar;
        List<ProductoCarrito> carritoLista = new List<ProductoCarrito>();
        ToolTip ayuda = new ToolTip();

        int idUsuarioActual = 0;
        string nombreUsuario = "";
        string tipoUsuario = "";

        public Form1()
        {
            this.Text = "Tienda";
            this.Size = new Size(930, 680);
            this.StartPosition = FormStartPosition.CenterScreen;

            botonInicio = crearBotonMenu("INICIO", 20);
            botonInicio.Click += delegate { inicio(); };

            botonProductos = crearBotonMenu("PRODUCTOS", 130);
            botonProductos.Click += delegate { productos(); };

            botonCarrito = crearBotonMenu("CARRITO", 260);
            botonCarrito.Click += delegate
            {
                if (!haySesion())
                {
                    MessageBox.Show("Primero inicia sesión para ver tu carrito.");
                    login();
                    return;
                }

                carrito();
            };

            botonAdmin = crearBotonMenu("ADMIN", 370);
            botonAdmin.Click += delegate { verProductosAdmin(); };
            botonAdmin.Visible = false;
            botonAdmin.Enabled = false;

            botonLogin = new Button();
            botonLogin.Text = "Iniciar sesión";
            botonLogin.Location = new Point(610, 20);
            botonLogin.Size = new Size(120, 32);
            botonLogin.Click += delegate { login(); };
            this.Controls.Add(botonLogin);

            botonCerrar = new Button();
            botonCerrar.Text = "Cerrar sesión";
            botonCerrar.Location = new Point(740, 20);
            botonCerrar.Size = new Size(120, 32);
            botonCerrar.Visible = false;
            botonCerrar.Click += delegate { cerrarSesion(); };
            this.Controls.Add(botonCerrar);

            pantalla = new Panel();
            pantalla.Location = new Point(20, 70);
            pantalla.Size = new Size(870, 560);
            pantalla.BorderStyle = BorderStyle.FixedSingle;
            pantalla.AutoScroll = true;
            this.Controls.Add(pantalla);

            ayuda.SetToolTip(botonInicio, "Ir a la pantalla principal.");
            ayuda.SetToolTip(botonProductos, "Ver productos disponibles.");
            ayuda.SetToolTip(botonCarrito, "Ver tu carrito.");
            ayuda.SetToolTip(botonLogin, "Iniciar sesión o crear cuenta.");
            ayuda.SetToolTip(botonCerrar, "Cerrar la sesión actual.");

            actualizarMenu();
            inicio();
        }

        Button crearBotonMenu(string texto, int x)
        {
            Button b = new Button();
            b.Text = texto;
            b.Location = new Point(x, 20);
            b.Size = new Size(110, 32);
            this.Controls.Add(b);
            return b;
        }

        bool haySesion()
        {
            return idUsuarioActual > 0;
        }

        void actualizarMenu()
        {
            botonInicio.Visible = true;
            botonProductos.Visible = true;
            botonCarrito.Visible = haySesion();
            botonLogin.Visible = !haySesion();
            botonCerrar.Visible = haySesion();

            botonAdmin.Visible = haySesion() && tipoUsuario == "admin";
            botonAdmin.Enabled = botonAdmin.Visible;
        }

        void limpiar()
        {
            pantalla.Controls.Clear();
        }

        void cerrarSesion()
        {
            DialogResult r = MessageBox.Show("¿Seguro que deseas cerrar sesión?", "Confirmar", MessageBoxButtons.YesNo);

            if (r != DialogResult.Yes)
            {
                return;
            }

            idUsuarioActual = 0;
            nombreUsuario = "";
            tipoUsuario = "";
            carritoLista.Clear();

            actualizarMenu();
            inicio();
        }

        bool correoValido(string correo)
        {
            return Regex.IsMatch(correo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        bool contraValida(string contra)
        {
            bool letra = Regex.IsMatch(contra, @"[A-Za-z]");
            bool numero = Regex.IsMatch(contra, @"[0-9]");
            return contra.Length >= 8 && letra && numero;
        }

        bool telefonoValido(string tel)
        {
            return Regex.IsMatch(tel.Trim(), @"^[0-9]{10}$");
        }

        bool soloLetras(string texto)
        {
            return Regex.IsMatch(texto.Trim(), @"^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$");
        }

        bool textoDireccionValido(string texto)
        {
            return Regex.IsMatch(texto.Trim(), @"^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9 #.-]+$");
        }

        void llenarPreguntas(ComboBox c)
        {
            c.Items.Clear();
            c.Items.Add("Color favorito");
            c.Items.Add("Nombre de tu primera mascota");
            c.Items.Add("Comida favorita");
            c.Items.Add("Ciudad donde naciste");
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.SelectedIndex = 0;
        }

        void login()
        {
            limpiar();

            Label titulo = tituloPantalla("Inicio de sesión", 310, 40);

            Label lCorreo = etiqueta("Correo:", 260, 120);
            TextBox correo = caja(260, 145, 300);
            Label ayudaCorreo = ayudaTexto("Ejemplo: usuario@gmail.com", 260, 172);

            Label lContra = etiqueta("Contraseña:", 260, 205);
            TextBox contra = caja(260, 230, 300);
            contra.PasswordChar = '*';
            Label ayudaPass = ayudaTexto("Mínimo 8 caracteres", 260, 257);

            Button entrar = boton("Entrar", 260, 300, 110, 36);
            Button crear = boton("Crear cuenta", 385, 300, 120, 36);
            Button recuperar = boton("Recuperar", 520, 300, 110, 36);
            recuperar.Visible = false;

            ayuda.SetToolTip(correo, "Escribe tu correo registrado.");
            ayuda.SetToolTip(contra, "Contraseña con mínimo 8 caracteres, letras y números.");
            ayuda.SetToolTip(entrar, "Entrar a la tienda.");
            ayuda.SetToolTip(crear, "Crear una cuenta nueva.");
            ayuda.SetToolTip(recuperar, "Recuperar contraseña si olvidaste tus datos.");

            crear.Click += delegate { crearCuenta(); };
            recuperar.Click += delegate { recuperarContra(); };

            contra.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    entrar.PerformClick();
                }
            };

            entrar.Click += delegate
            {
                string c = correo.Text.Trim().ToLower();
                string p = contra.Text;

                if (c == "" || p.Trim() == "")
                {
                    MessageBox.Show("Completa correo y contraseña.");
                    return;
                }

                if (!correoValido(c))
                {
                    MessageBox.Show("Correo inválido. Ejemplo correcto: usuario@gmail.com");
                    return;
                }

                string mensaje;
                int id;
                string nombre, tipo;

                bool ok = UsuarioDatos.Login(c, p, out id, out nombre, out tipo, out mensaje);

                if (ok)
                {
                    idUsuarioActual = id;
                    nombreUsuario = nombre;
                    tipoUsuario = tipo;
                    actualizarMenu();
                    MessageBox.Show("Bienvenido " + nombreUsuario + ".");
                    inicio();
                }
                else
                {
                    MessageBox.Show(mensaje);
                    recuperar.Visible = true;
                }
            };

            correo.Focus();
        }

        void crearCuenta()
        {
            limpiar();

            tituloPantalla("Crear cuenta", 40, 25);

            etiqueta("Nombre:", 45, 80);
            TextBox nombre = caja(190, 80, 280);
            ayudaTexto("Mínimo 3 letras, solo letras y espacios.", 190, 107);

            etiqueta("Correo:", 45, 140);
            TextBox correo = caja(190, 140, 280);
            ayudaTexto("Ejemplo: usuario@gmail.com", 190, 167);

            etiqueta("Edad:", 45, 200);
            TextBox edad = caja(190, 200, 280);
            ayudaTexto("Debes ser mayor de 18 años.", 190, 227);

            etiqueta("Teléfono:", 45, 260);
            TextBox telefono = caja(190, 260, 280);
            ayudaTexto("10 números.", 190, 287);

            etiqueta("Pregunta:", 45, 320);
            ComboBox pregunta = new ComboBox();
            pregunta.Location = new Point(190, 320);
            pregunta.Size = new Size(280, 25);
            llenarPreguntas(pregunta);
            pantalla.Controls.Add(pregunta);

            etiqueta("Respuesta:", 45, 360);
            TextBox respuesta = caja(190, 360, 280);
            ayudaTexto("Solo letras y mínimo 3 caracteres.", 190, 387);

            etiqueta("Contraseña:", 45, 420);
            TextBox pass = caja(190, 420, 280);
            pass.PasswordChar = '*';
            ayudaTexto("Mínimo 8 caracteres, letras y números.", 190, 447);

            Button guardar = boton("Guardar", 190, 490, 120, 36);
            Button volver = boton("Volver", 330, 490, 120, 36);
            volver.Click += delegate { login(); };

            guardar.Click += delegate
            {
                int edadNum;

                string n = nombre.Text.Trim();
                string c = correo.Text.Trim().ToLower();
                string t = telefono.Text.Trim();
                string r = respuesta.Text.Trim();
                string p = pass.Text;

                if (n == "" || c == "" || edad.Text.Trim() == "" || t == "" || r == "" || p.Trim() == "")
                {
                    MessageBox.Show("Completa todos los campos.");
                    return;
                }

                if (!soloLetras(n) || n.Length < 3)
                {
                    MessageBox.Show("El nombre solo debe tener letras y mínimo 3 caracteres.");
                    return;
                }

                if (!correoValido(c))
                {
                    MessageBox.Show("Correo inválido. Ejemplo correcto: usuario@gmail.com");
                    return;
                }

                if (!int.TryParse(edad.Text.Trim(), out edadNum) || edadNum < 18 || edadNum > 100)
                {
                    MessageBox.Show("Edad inválida");
                    return;
                }

                if (!telefonoValido(t))
                {
                    MessageBox.Show("Teléfono inválido, debe tener 10 números.");
                    return;
                }

                if (!soloLetras(r) || r.Length < 3)
                {
                    MessageBox.Show("La respuesta de seguridad solo debe contener letras ");
                    return;
                }

                if (!contraValida(p))
                {
                    MessageBox.Show("La contraseña debe tener mínimo 8 caracteres, una letra y un número.");
                    return;
                }

                if (p.Trim().ToLower() == n.ToLower() || p.Trim().ToLower() == c.ToLower())
                {
                    MessageBox.Show("La contraseña no puede ser igual al nombre o correo.");
                    return;
                }

                string mensaje;
                bool ok = UsuarioDatos.Crear(n, c, t, p, edadNum, pregunta.Text, r, out mensaje);

                if (ok)
                {
                    MessageBox.Show("Cuenta creada correctamente.");
                    login();
                }
                else
                {
                    MessageBox.Show(mensaje);
                }
            };
        }

        void recuperarContra()
        {
            limpiar();

            tituloPantalla("Recuperar contraseña", 40, 30);

            etiqueta("Correo:", 45, 95);
            TextBox correo = caja(190, 95, 280);

            etiqueta("Pregunta:", 45, 145);
            ComboBox pregunta = new ComboBox();
            pregunta.Location = new Point(190, 145);
            pregunta.Size = new Size(280, 25);
            llenarPreguntas(pregunta);
            pantalla.Controls.Add(pregunta);

            etiqueta("Respuesta:", 45, 195);
            TextBox respuesta = caja(190, 195, 280);
            ayudaTexto("Solo letras y mínimo 3 caracteres.", 190, 222);

            etiqueta("Nueva contraseña:", 45, 255);
            TextBox nueva = caja(190, 255, 280);
            nueva.PasswordChar = '*';
            ayudaTexto("Mínimo 8 caracteres, letras y números.", 190, 282);

            Button cambiar = boton("Cambiar", 190, 330, 120, 36);
            Button volver = boton("Volver", 330, 330, 120, 36);
            volver.Click += delegate { login(); };

            cambiar.Click += delegate
            {
                string c = correo.Text.Trim().ToLower();
                string r = respuesta.Text.Trim();
                string n = nueva.Text;

                if (c == "" || r == "" || n.Trim() == "")
                {
                    MessageBox.Show("Completa todos los campos.");
                    return;
                }

                if (!correoValido(c))
                {
                    MessageBox.Show("Correo inválido.");
                    return;
                }

                if (!soloLetras(r) || r.Length < 3)
                {
                    MessageBox.Show("La respuesta solo debe contener letras y mínimo 3 caracteres.");
                    return;
                }

                if (!contraValida(n))
                {
                    MessageBox.Show("La nueva contraseña debe tener mínimo 8 caracteres, una letra y un número.");
                    return;
                }

                string mensaje;
                bool ok = UsuarioDatos.Recuperar(c, pregunta.Text, r, n, out mensaje);

                if (ok)
                {
                    MessageBox.Show("Contraseña actualizada correctamente.");
                    login();
                }
                else
                {
                    MessageBox.Show(mensaje);
                }
            };
        }

        void inicio()
        {
            limpiar();

            Label titulo = tituloPantalla("NEW SPORT", 340, 30);

            if (haySesion())
            {
                Label sesion = etiqueta("Sesión: " + nombreUsuario + " | Rol: " + tipoUsuario, 30, 25);
                sesion.ForeColor = Color.DarkSlateGray;
            }

            Label texto = etiqueta("Productos destacados", 40, 100);
            texto.Font = new Font("Arial", 14, FontStyle.Bold);

            List<Producto> lista = listaProductosSegura();

            int x = 55;
            int mostrados = 0;

            for (int i = 0; i < lista.Count && mostrados < 3; i++)
            {
                if (lista[i].stock_actual > 0)
                {
                    tarjetaInicio(lista[i], x, 155);
                    x += 270;
                    mostrados++;
                }
            }
        }

        void productos()
        {
            limpiar();
            pantalla.AutoScroll = true;

            tituloPantalla("PRODUCTOS", 35, 20);

            etiqueta("Calzado", 110, 60);
            etiqueta("Ropa", 380, 60);
            etiqueta("Accesorios", 650, 60);

            List<Producto> lista = listaProductosSegura();

            int calzado = 0, ropa = 0, accesorios = 0;

            for (int i = 0; i < lista.Count; i++)
            {
                Producto p = lista[i];

                if (p.id_categoria == 1)
                {
                    cuadroProducto(p, 55, 90 + (calzado * 155));
                    calzado++;
                }
                else if (p.id_categoria == 2)
                {
                    cuadroProducto(p, 325, 90 + (ropa * 155));
                    ropa++;
                }
                else if (p.id_categoria == 3)
                {
                    cuadroProducto(p, 595, 90 + (accesorios * 155));
                    accesorios++;
                }
            }
        }

        List<Producto> listaProductosSegura()
        {
            try
            {
                return ProductoDatos.Listar();
            }
            catch
            {
                MessageBox.Show("No se pudieron cargar los productos. Revisa la conexión con MySQL.");
                return new List<Producto>();
            }
        }

        void tarjetaInicio(Producto p, int x, int y)
        {
            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(225, 320);
            panel.BorderStyle = BorderStyle.FixedSingle;
            pantalla.Controls.Add(panel);

            PictureBox img = imagenProducto(p.imagen, 58, 20, 105, 105);
            panel.Controls.Add(img);

            Label nombre = new Label();
            nombre.Text = p.nombre_producto;
            nombre.Location = new Point(25, 140);
            nombre.Size = new Size(170, 25);
            nombre.TextAlign = ContentAlignment.MiddleCenter;
            panel.Controls.Add(nombre);

            Label precio = new Label();
            precio.Text = "$" + p.precio;
            precio.Location = new Point(25, 170);
            precio.Size = new Size(170, 25);
            precio.TextAlign = ContentAlignment.MiddleCenter;
            panel.Controls.Add(precio);

            Label stock = new Label();
            stock.Text = "Stock: " + p.stock_actual;
            stock.Location = new Point(25, 198);
            stock.Size = new Size(170, 25);
            stock.TextAlign = ContentAlignment.MiddleCenter;
            panel.Controls.Add(stock);

            ComboBox talla = comboTalla(48, 230, 130);
            panel.Controls.Add(talla);

            Button agregar = botonLocal("Agregar", 58, 270, 105, 32);
            agregar.Enabled = p.stock_actual > 0;
            agregar.Text = p.stock_actual > 0 ? "Agregar" : "Sin stock";
            ayuda.SetToolTip(agregar, "Debes iniciar sesión para agregar al carrito.");
            agregar.Click += delegate { intentarAgregar(p, talla.Text); };
            panel.Controls.Add(agregar);
        }

        void cuadroProducto(Producto p, int x, int y)
        {
            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(245, 140);
            panel.BorderStyle = BorderStyle.FixedSingle;
            pantalla.Controls.Add(panel);

            PictureBox img = imagenProducto(p.imagen, 10, 32, 62, 62);
            panel.Controls.Add(img);

            Label nombre = new Label();
            nombre.Text = p.nombre_producto;
            nombre.Location = new Point(85, 15);
            nombre.Size = new Size(95, 22);
            panel.Controls.Add(nombre);

            Label precio = new Label();
            precio.Text = "$" + p.precio;
            precio.Location = new Point(175, 15);
            precio.Size = new Size(60, 22);
            precio.TextAlign = ContentAlignment.MiddleRight;
            panel.Controls.Add(precio);

            Label stock = new Label();
            stock.Text = "Stock: " + p.stock_actual;
            stock.Location = new Point(85, 43);
            stock.Size = new Size(120, 22);
            panel.Controls.Add(stock);

            ComboBox talla = comboTalla(85, 72, 110);
            panel.Controls.Add(talla);

            Button agregar = botonLocal("Agregar", 125, 105, 85, 28);
            agregar.Enabled = p.stock_actual > 0;
            agregar.Text = p.stock_actual > 0 ? "Agregar" : "Sin stock";
            agregar.Click += delegate { intentarAgregar(p, talla.Text); };
            panel.Controls.Add(agregar);
        }

        PictureBox imagenProducto(string ruta, int x, int y, int w, int h)
        {
            PictureBox img = new PictureBox();
            img.Location = new Point(x, y);
            img.Size = new Size(w, h);
            img.BackColor = Color.LightGray;
            img.SizeMode = PictureBoxSizeMode.StretchImage;

            try
            {
                if (File.Exists(ruta))
                {
                    img.Image = Image.FromFile(ruta);
                }
                else if (File.Exists("Imagenes/default.png"))
                {
                    img.Image = Image.FromFile("Imagenes/default.png");
                }
            }
            catch
            {
                img.BackColor = Color.LightGray;
            }

            return img;
        }

        ComboBox comboTalla(int x, int y, int w)
        {
            ComboBox c = new ComboBox();
            c.Location = new Point(x, y);
            c.Size = new Size(w, 25);
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Items.Add("Chica");
            c.Items.Add("Mediana");
            c.Items.Add("Grande");
            c.Items.Add("Extra grande");
            c.SelectedIndex = 1;
            ayuda.SetToolTip(c, "Selecciona la talla.");
            return c;
        }

        void intentarAgregar(Producto p, string talla)
        {
            if (!haySesion())
            {
                MessageBox.Show("Inicia sesión para agregar productos al carrito.");
                login();
                return;
            }

            Producto actual = ProductoDatos.Buscar(p.id_producto);

            if (actual == null)
            {
                MessageBox.Show("El producto ya no existe.");
                productos();
                return;
            }

            if (actual.stock_actual <= 0)
            {
                MessageBox.Show("Producto sin stock.");
                productos();
                return;
            }

            agregarAlCarrito(actual, talla);
        }

        void agregarAlCarrito(Producto p, string talla)
        {
            for (int i = 0; i < carritoLista.Count; i++)
            {
                if (carritoLista[i].id_producto == p.id_producto && carritoLista[i].talla == talla)
                {
                    if (carritoLista[i].cantidad + 1 > p.stock_actual)
                    {
                        MessageBox.Show("No hay suficiente stock disponible.");
                        return;
                    }

                    carritoLista[i].cantidad++;
                    MessageBox.Show("Producto agregado al carrito.");
                    return;
                }
            }

            ProductoCarrito item = new ProductoCarrito();
            item.id_producto = p.id_producto;
            item.nombre = p.nombre_producto;
            item.precio = p.precio;
            item.talla = talla;
            item.cantidad = 1;
            carritoLista.Add(item);

            MessageBox.Show("Producto agregado al carrito.");
        }

        void carrito()
        {
            limpiar();

            tituloPantalla("CARRITO", 35, 25);

            if (carritoLista.Count == 0)
            {
                Label vacio = etiqueta("Tu carrito está vacío.", 50, 100);
                vacio.Font = new Font("Arial", 14, FontStyle.Bold);
                return;
            }

            DataGridView tabla = new DataGridView();
            tabla.Location = new Point(35, 80);
            tabla.Size = new Size(780, 280);
            configurarTabla(tabla);
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            tabla.Columns.Add("p", "PRODUCTO");
            tabla.Columns.Add("t", "TALLA");
            tabla.Columns.Add("c", "CANTIDAD");
            tabla.Columns.Add("pr", "PRECIO");
            tabla.Columns.Add("s", "SUBTOTAL");
            tabla.Columns.Add("e", "ELIMINAR");
            quitarFlechitas(tabla);

            decimal total = 0;

            for (int i = 0; i < carritoLista.Count; i++)
            {
                decimal sub = carritoLista[i].subtotal();
                tabla.Rows.Add(carritoLista[i].nombre, carritoLista[i].talla, carritoLista[i].cantidad, "$" + carritoLista[i].precio, "$" + sub, "Eliminar");
                total += sub;
            }

            pantalla.Controls.Add(tabla);

            tabla.CellClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 5)
                {
                    carritoLista.RemoveAt(e.RowIndex);
                    carrito();
                }
            };

            Label totalLbl = etiqueta("TOTAL: $" + total, 550, 385);
            totalLbl.Font = new Font("Arial", 14, FontStyle.Bold);

            Button confirmar = boton("Confirmar", 540, 435, 130, 36);
            Button cancelar = boton("Cancelar compra", 690, 435, 140, 36);

            confirmar.Click += delegate { pedirDireccion(); };
            cancelar.Click += delegate
            {
                DialogResult r = MessageBox.Show("¿Seguro que deseas cancelar la compra?", "Confirmar", MessageBoxButtons.YesNo);

                if (r == DialogResult.Yes)
                {
                    carritoLista.Clear();
                    carrito();
                }
            };
        }

        void pedirDireccion()
        {
            if (carritoLista.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.");
                return;
            }

            limpiar();

            tituloPantalla("Dirección de envío", 40, 25);

            etiqueta("Calle:", 50, 90);
            TextBox calle = caja(190, 90, 280);

            etiqueta("Número:", 50, 135);
            TextBox numero = caja(190, 135, 280);

            etiqueta("Colonia:", 50, 180);
            TextBox colonia = caja(190, 180, 280);

            etiqueta("Ciudad:", 50, 225);
            TextBox ciudad = caja(190, 225, 280);
            ayudaTexto("Solo letras y espacios.", 190, 252);

            etiqueta("Estado:", 50, 285);
            TextBox estado = caja(190, 285, 280);
            ayudaTexto("Solo letras y espacios.", 190, 312);

            etiqueta("Código postal:", 50, 345);
            TextBox cp = caja(190, 345, 280);
            ayudaTexto("Debe tener 5 números.", 190, 372);

            Button terminar = boton("Confirmar pedido", 190, 425, 150, 36);
            Button volver = boton("Volver", 360, 425, 120, 36);
            volver.Click += delegate { carrito(); };

            terminar.Click += delegate
            {
                terminar.Enabled = false;

                string ca = calle.Text.Trim();
                string nu = numero.Text.Trim();
                string co = colonia.Text.Trim();
                string ci = ciudad.Text.Trim();
                string es = estado.Text.Trim();
                string cod = cp.Text.Trim();

                if (ca == "" || nu == "" || co == "" || ci == "" || es == "" || cod == "")
                {
                    MessageBox.Show("Completa toda la dirección.");
                    terminar.Enabled = true;
                    return;
                }

                if (!textoDireccionValido(ca) || !textoDireccionValido(co))
                {
                    MessageBox.Show("Calle y colonia solo pueden contener letras, números y espacios.");
                    terminar.Enabled = true;
                    return;
                }

                if (!soloLetras(ci) || !soloLetras(es))
                {
                    MessageBox.Show("Ciudad y estado solo deben contener letras y espacios.");
                    terminar.Enabled = true;
                    return;
                }

                if (!Regex.IsMatch(cod, @"^[0-9]{5}$"))
                {
                    MessageBox.Show("Código postal inválido. Debe tener 5 números.");
                    terminar.Enabled = true;
                    return;
                }

                string mensaje;
                bool ok = PedidoDatos.Guardar(idUsuarioActual, carritoLista, ca, nu, co, ci, es, cod, out mensaje);

                if (ok)
                {
                    carritoLista.Clear();
                    MessageBox.Show("Pedido realizado correctamente.");
                    productos();
                }
                else
                {
                    MessageBox.Show(mensaje);
                    terminar.Enabled = true;
                }
            };
        }

        void verProductosAdmin()
        {
            if (!haySesion() || tipoUsuario != "admin")
            {
                MessageBox.Show("Solo un administrador puede entrar aquí.");
                return;
            }

            limpiar();

            tituloPantalla("Panel administrador - Productos", 30, 20);

            Label ayudaAdmin = etiqueta("Selecciona un producto de la tabla para editarlo o eliminarlo.", 30, 55);
            ayudaAdmin.ForeColor = Color.Gray;

            DataGridView tabla = new DataGridView();
            tabla.Location = new Point(30, 85);
            tabla.Size = new Size(570, 390);
            configurarTabla(tabla);
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            tabla.Columns.Add("id", "ID");
            tabla.Columns.Add("nombre", "NOMBRE");
            tabla.Columns.Add("precio", "PRECIO");
            tabla.Columns.Add("stock", "STOCK");
            tabla.Columns.Add("cat", "CAT");
            quitarFlechitas(tabla);

            List<Producto> lista = listaProductosSegura();

            for (int i = 0; i < lista.Count; i++)
            {
                tabla.Rows.Add(lista[i].id_producto, lista[i].nombre_producto, lista[i].precio, lista[i].stock_actual, lista[i].id_categoria);
            }

            pantalla.Controls.Add(tabla);

            Button agregar = boton("Agregar nuevo", 640, 100, 170, 40);
            Button editar = boton("Editar seleccionado", 640, 160, 170, 40);
            Button eliminar = boton("Eliminar seleccionado", 640, 220, 170, 40);
            Button volver = boton("Volver inicio", 640, 280, 170, 40);

            ayuda.SetToolTip(agregar, "Registrar un producto nuevo.");
            ayuda.SetToolTip(editar, "Selecciona primero un producto de la tabla.");
            ayuda.SetToolTip(eliminar, "Selecciona primero un producto de la tabla.");

            agregar.Click += delegate { formularioProducto(false, 0); };

            editar.Click += delegate
            {
                if (tabla.CurrentRow == null)
                {
                    MessageBox.Show("Primero selecciona un producto.");
                    return;
                }

                int id = Convert.ToInt32(tabla.CurrentRow.Cells[0].Value);
                formularioProducto(true, id);
            };

            eliminar.Click += delegate
            {
                if (tabla.CurrentRow == null)
                {
                    MessageBox.Show("Primero selecciona un producto.");
                    return;
                }

                int id = Convert.ToInt32(tabla.CurrentRow.Cells[0].Value);

                DialogResult r = MessageBox.Show("¿Seguro que deseas eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo);

                if (r != DialogResult.Yes)
                {
                    return;
                }

                string mensaje;
                bool ok = ProductoDatos.Eliminar(id, out mensaje);

                MessageBox.Show(ok ? "Producto eliminado." : mensaje);
                verProductosAdmin();
            };

            volver.Click += delegate { inicio(); };
        }

        void formularioProducto(bool editar, int id)
        {
            limpiar();

            tituloPantalla(editar ? "Editar producto" : "Agregar producto", 40, 25);

            etiqueta("Nombre:", 60, 90);
            TextBox nombre = caja(190, 90, 300);

            etiqueta("Precio:", 60, 145);
            TextBox precio = caja(190, 145, 300);

            etiqueta("Stock:", 60, 200);
            TextBox stock = caja(190, 200, 300);

            etiqueta("Categoría:", 60, 255);
            ComboBox categoria = new ComboBox();
            categoria.Location = new Point(190, 255);
            categoria.Size = new Size(300, 25);
            categoria.DropDownStyle = ComboBoxStyle.DropDownList;
            categoria.Items.Add("1 - Calzado");
            categoria.Items.Add("2 - Ropa");
            categoria.Items.Add("3 - Accesorios");
            categoria.SelectedIndex = 0;
            pantalla.Controls.Add(categoria);

            etiqueta("Imagen:", 60, 310);
            TextBox imagen = caja(190, 310, 300);
            imagen.Text = "Imagenes/default.png";

            Button buscar = boton("Buscar", 510, 310, 90, 28);
            buscar.Click += delegate
            {
                OpenFileDialog abrir = new OpenFileDialog();
                abrir.Filter = "Imagenes|*.png;*.jpg;*.jpeg";

                if (abrir.ShowDialog() == DialogResult.OK)
                {
                    string carpeta = Path.Combine(Application.StartupPath, "Imagenes");

                    if (!Directory.Exists(carpeta))
                    {
                        Directory.CreateDirectory(carpeta);
                    }

                    string archivo = Path.GetFileName(abrir.FileName);
                    string destino = Path.Combine(carpeta, archivo);
                    File.Copy(abrir.FileName, destino, true);
                    imagen.Text = "Imagenes/" + archivo;
                }
            };

            if (editar)
            {
                Producto p = ProductoDatos.Buscar(id);

                if (p == null)
                {
                    MessageBox.Show("No existe ese producto.");
                    verProductosAdmin();
                    return;
                }

                nombre.Text = p.nombre_producto;
                precio.Text = p.precio.ToString();
                stock.Text = p.stock_actual.ToString();
                imagen.Text = p.imagen;
                categoria.SelectedIndex = p.id_categoria - 1;
            }

            Button guardar = boton("Guardar", 190, 380, 120, 36);
            Button volver = boton("Volver", 330, 380, 120, 36);

            volver.Click += delegate { verProductosAdmin(); };

            guardar.Click += delegate
            {
                string n = nombre.Text.Trim();
                decimal precioNum;
                int stockNum;

                if (n == "" || precio.Text.Trim() == "" || stock.Text.Trim() == "")
                {
                    MessageBox.Show("Completa todos los campos.");
                    return;
                }

                if (!Regex.IsMatch(n, @"^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9 ]+$") || n.Length < 2)
                {
                    MessageBox.Show("El nombre del producto solo debe tener letras, números y espacios.");
                    return;
                }
                if (!decimal.TryParse(precio.Text.Trim(), out precioNum) || precioNum <= 0 || precioNum > 200000)
                {
                    MessageBox.Show("Precio inválido. Máximo permitido: $200,000.00");
                    return;
                }

                if (!int.TryParse(stock.Text.Trim(), out stockNum) || stockNum < 0 || stockNum > 1000)
                {
                    MessageBox.Show("Stock inválido. Máximo permitido: 1000 productos.");
                    return;
                }

                string img = imagen.Text.Trim();

                if (img == "" || !File.Exists(img))
                {
                    img = "Imagenes/default.png";
                }

                try
                {
                    if (editar)
                    {
                        ProductoDatos.Editar(id, n, precioNum, stockNum, img, categoria.SelectedIndex + 1);
                        MessageBox.Show("Producto actualizado.");
                    }
                    else
                    {
                        ProductoDatos.Agregar(n, precioNum, stockNum, img, categoria.SelectedIndex + 1);
                        MessageBox.Show("Producto agregado.");
                    }

                    verProductosAdmin();
                }
                catch
                {
                    MessageBox.Show("No se pudo guardar el producto.");
                }
            };
        }

        Label tituloPantalla(string texto, int x, int y)
        {
            Label l = new Label();
            l.Text = texto;
            l.Font = new Font("Arial", 20, FontStyle.Bold);
            l.Location = new Point(x, y);
            l.AutoSize = true;
            pantalla.Controls.Add(l);
            return l;
        }

        Label etiqueta(string texto, int x, int y)
        {
            Label l = new Label();
            l.Text = texto;
            l.Location = new Point(x, y);
            l.AutoSize = true;
            pantalla.Controls.Add(l);
            return l;
        }

        Label ayudaTexto(string texto, int x, int y)
        {
            Label l = etiqueta(texto, x, y);
            l.ForeColor = Color.Gray;
            return l;
        }

        TextBox caja(int x, int y, int w)
        {
            TextBox t = new TextBox();
            t.Location = new Point(x, y);
            t.Size = new Size(w, 25);
            pantalla.Controls.Add(t);
            return t;
        }

        Button boton(string texto, int x, int y, int w, int h)
        {
            Button b = new Button();
            b.Text = texto;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            pantalla.Controls.Add(b);
            return b;
        }

        Button botonLocal(string texto, int x, int y, int w, int h)
        {
            Button b = new Button();
            b.Text = texto;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            return b;
        }

        void configurarTabla(DataGridView tabla)
        {
            tabla.ReadOnly = true;
            tabla.RowHeadersVisible = false;
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.MultiSelect = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        void quitarFlechitas(DataGridView tabla)
        {
            foreach (DataGridViewColumn col in tabla.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
    }
}
