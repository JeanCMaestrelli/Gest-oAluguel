import Vue from "vue";
import Router from "vue-router";
import Login from "./components/Login.vue"
import Usuario from "./components/Usuario.vue"
import Home from "./components/Home.vue"
import ModeloContratos from "./components/ModeloContratos.vue"
import TipoAbatimento from "./components/TipoAbatimento.vue"
import PerfilAcesso from "./components/PerfilAcesso.vue"
import Contratos from "./components/Contratos.vue"
import ContratoAluguelFixo from "./components/ContratoAluguelFixo.vue"
import EditarContrato from "./components/EditarContrato.vue"
import PrestacoesConta from "./components/PrestacoesConta.vue"

Vue.use(Router);

export default new Router({
    mode: 'history',
    base: process.env.BASE_URL,
    routes: [
        {
            path: "/",
            name: "login",
            component: Login
        },
        {
            path: "/home",
            name: "home",
            component: Home
        },
        {
            path: "/usuario",
            name: "usuario",
            component: Usuario
        },
        {
            path: "/modeloContratos",
            name: "modeloContratos",
            component: ModeloContratos
        },
        {
            path: "/tipoAbatimento",
            name: "tipoAbatimento",
            component: TipoAbatimento
        },
        {
            path: "/perfilAcesso",
            name: "perfilAcesso",
            component: PerfilAcesso
        },
        {
            path: "/contratos",
            name: "",
            component: Contratos
        },
        {
            path: "/contratoAluguelFixo/",
            name: "contratoAluguelFixo",
            component: ContratoAluguelFixo
        }
        ,
        {
            path: "/editarContrato/:idContratoEditar",
            name: "editarContrato",
            component: EditarContrato,
            props: true
        }
        ,
        {
            path: "/PrestacoesConta",
            name: "PrestacoesConta",
            component: PrestacoesConta,
            props: true
        }
    ]
})