<template>
    <div>
        <nav id="nav-main" class="navbar navbar-expand-sm navbar-toggleable-sm mb-3">
            <div class="container-fluid menu-header">
                <router-link to="/home">Gestão Aluguel</router-link>
                <div class="navbar-collapse collapse d-sm-inline-flex menu" id="teste">
                    <ul>
                        <b-dropdown class="btn-nav" text="Sistema">
                            <router-link class="dropdown-item" to="/usuario">Usuários</router-link>
                            <router-link class="dropdown-item" to="/perfilAcesso">Perfil de acesso</router-link>
                        </b-dropdown>
                        <b-dropdown class="btn-nav" text="Cadastros">
                            <router-link class="dropdown-item" to="/modeloContratos">Modalidade de contrato</router-link>
                            <router-link class="dropdown-item" to="/tipoAbatimento">Tipos de abatimento</router-link>
                        </b-dropdown>
                        <b-dropdown class="btn-nav" text="Operações">
                            <router-link class="dropdown-item" to="/contratos">Contrato</router-link>
                            <router-link class="dropdown-item" to="/PrestacoesConta">Prestação de contas</router-link>
                        </b-dropdown>
                        <b-dropdown class="btn-nav" text="Relatórios">
                            <router-link class="dropdown-item" to="">Prestação de conta</router-link>
                            <router-link class="dropdown-item" to="">Lista de contratos</router-link>
                        </b-dropdown>
                    </ul>
                </div>
                Olá {{user.nome}}
            </div>
        </nav>        
    </div>
</template>

<script>
export default {
    name: "theHeader",
    data(){
        return{
            user: this.$store.state.user
        }
    }
}
</script>

<style scoped>

.btn-nav {
    margin-right: 3px;
}

.menu {
    justify-content: left;
}

.menu-header {
    border-bottom: 1px solid black;
}

ul {
    margin-top: 10px;
}
</style>