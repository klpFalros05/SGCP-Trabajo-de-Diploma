using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmGrupos_UI : Form
    {
        private CtrlGrupo_BLL ctrlGrupo = new CtrlGrupo_BLL();
        private List<Grupo_BE> grupos = new List<Grupo_BE>();
        private List<Accion_BE> acciones = new List<Accion_BE>();
        private Grupo_BE seleccionado;

        private TextBox txtNombre, txtDescripcion;
        private CheckedListBox clbAcciones, clbSubgrupos;
        private TreeView arbol;
        private DataGridView dgvGrupos;
        private Button btnEliminar;

        public FrmGrupos_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Grupos y permisos");

            GroupBox grpLista = Controles_UI.Grupo(this, "Grupos", 20, 50, 370, 580);
            dgvGrupos = Controles_UI.Grilla(grpLista, 15, 28, 340, 250);
            Controles_UI.Etiqueta(grpLista, "Permisos efectivos del grupo seleccionado", 15, 290);
            arbol = new TreeView { Location = new Point(15, 310), Size = new Size(340, 255) };
            grpLista.Controls.Add(arbol);
            Controles_UI.LetraNormal(grpLista);

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos del grupo", 405, 50, 655, 530);
            Controles_UI.Etiqueta(grpDatos, "Nombre *", 15, 33);
            txtNombre = Controles_UI.Texto(grpDatos, 110, 30, 525);
            Controles_UI.Etiqueta(grpDatos, "Descripción", 15, 68);
            txtDescripcion = Controles_UI.Texto(grpDatos, 110, 65, 525);
            Controles_UI.Etiqueta(grpDatos, "Acciones (permisos simples)", 15, 105);
            clbAcciones = new CheckedListBox { Location = new Point(15, 125), Size = new Size(390, 390), CheckOnClick = true };
            grpDatos.Controls.Add(clbAcciones);
            Controles_UI.Etiqueta(grpDatos, "Subgrupos incluidos", 420, 105);
            clbSubgrupos = new CheckedListBox { Location = new Point(420, 125), Size = new Size(215, 300), CheckOnClick = true };
            grpDatos.Controls.Add(clbSubgrupos);
            Label lblAyuda = Controles_UI.Etiqueta(grpDatos, "Un grupo recibe todas las acciones de sus subgrupos. No se permiten ciclos.", 420, 435);
            lblAyuda.MaximumSize = new Size(215, 0);
            Controles_UI.LetraNormal(grpDatos);
            lblAyuda.ForeColor = Color.Gray;

            Button btnNuevo = Controles_UI.Boton(this, "Nuevo", 730, 590, 100);
            Button btnGuardar = Controles_UI.Boton(this, "Guardar", 840, 590, 110, Controles_UI.ColorPrimario);
            btnEliminar = Controles_UI.Boton(this, "Eliminar", 960, 590, 100, Controles_UI.ColorPeligro);
            // Permisos granulares: cada botón pide su propia acción
            Controles_UI.RequierePermiso(btnNuevo, "GRU_AGREGAR");
            Controles_UI.RequierePermiso(btnGuardar, "GRU_AGREGAR", "GRU_MODIFICAR");
            Controles_UI.RequierePermiso(btnEliminar, "GRU_ELIMINAR");

            btnNuevo.Click += (s, e) => LimpiarFormulario();
            btnGuardar.Click += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            dgvGrupos.SelectionChanged += (s, e) => MostrarSeleccionado();
            Load += (s, e) =>
            {
                acciones = ctrlGrupo.ListarAcciones();
                clbAcciones.Items.AddRange(acciones.ToArray());
                CargarGrupos();
                LimpiarFormulario();
            };
        }

        private void CargarGrupos()
        {
            grupos = ctrlGrupo.Listar();
            // La lista de subgrupos se carga antes que la grilla, porque al asignar
            // el DataSource se dispara SelectionChanged y se marcan sus casillas
            clbSubgrupos.Items.Clear();
            clbSubgrupos.Items.AddRange(grupos.ToArray());
            dgvGrupos.DataSource = grupos.Select(g => new
            {
                Grupo = g.Nombre,
                Acciones = g.ObtenerAcciones().Count,
                Subgrupos = g.Subgrupos.Count
            }).ToList();
            dgvGrupos.ClearSelection();
        }

        private void MostrarSeleccionado()
        {
            if (dgvGrupos.CurrentRow == null || !dgvGrupos.CurrentRow.Selected)
                return;
            seleccionado = grupos[dgvGrupos.CurrentRow.Index];
            txtNombre.Text = seleccionado.Nombre;
            txtDescripcion.Text = seleccionado.Descripcion;
            for (int i = 0; i < clbAcciones.Items.Count; i++)
                clbAcciones.SetItemChecked(i, seleccionado.Acciones.Any(a => a.Id == ((Accion_BE)clbAcciones.Items[i]).Id));
            for (int i = 0; i < clbSubgrupos.Items.Count; i++)
                clbSubgrupos.SetItemChecked(i, seleccionado.Subgrupos.Any(g => g.Id == ((Grupo_BE)clbSubgrupos.Items[i]).Id));
            btnEliminar.Enabled = true;
            MostrarArbol(seleccionado);
        }

        // Dibuja el árbol del Composite: grupos como nodos y acciones como hojas
        private void MostrarArbol(Grupo_BE grupo)
        {
            arbol.Nodes.Clear();
            arbol.Nodes.Add(CrearNodo(grupo));
            arbol.ExpandAll();
        }

        private TreeNode CrearNodo(Grupo_BE grupo)
        {
            TreeNode nodo = new TreeNode(grupo.Nombre + " (" + grupo.ObtenerAcciones().Count + " acciones)");
            foreach (Grupo_BE subgrupo in grupo.Subgrupos)
                nodo.Nodes.Add(CrearNodo(subgrupo));
            foreach (Accion_BE accion in grupo.Acciones)
                nodo.Nodes.Add(new TreeNode(accion.ToString()));
            return nodo;
        }

        private void LimpiarFormulario()
        {
            seleccionado = null;
            txtNombre.Clear();
            txtDescripcion.Clear();
            for (int i = 0; i < clbAcciones.Items.Count; i++)
                clbAcciones.SetItemChecked(i, false);
            for (int i = 0; i < clbSubgrupos.Items.Count; i++)
                clbSubgrupos.SetItemChecked(i, false);
            arbol.Nodes.Clear();
            btnEliminar.Enabled = false;
            dgvGrupos.ClearSelection();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            List<int> idsAcciones = clbAcciones.CheckedItems.Cast<Accion_BE>().Select(a => a.Id).ToList();
            List<int> idsSubgrupos = clbSubgrupos.CheckedItems.Cast<Grupo_BE>().Select(g => g.Id).ToList();
            ResultadoOperacion resultado = seleccionado == null
                ? ctrlGrupo.Agregar(txtNombre.Text, txtDescripcion.Text, idsAcciones, idsSubgrupos)
                : ctrlGrupo.Modificar(seleccionado.Id, txtNombre.Text, txtDescripcion.Text, idsAcciones, idsSubgrupos);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                CargarGrupos();
                LimpiarFormulario();
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionado == null || !Controles_UI.Confirmar("¿Desea eliminar el grupo " + seleccionado.Nombre + "?"))
                return;
            Controles_UI.MostrarResultado(ctrlGrupo.Eliminar(seleccionado.Id));
            CargarGrupos();
            LimpiarFormulario();
        }
    }
}
