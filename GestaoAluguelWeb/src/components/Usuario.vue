<template>
    <div>
        <b-button-group>
            <button type="button" id="newUser" @click="newUserModal()" v-b-modal.new-user class="btn btn-outline-primary newUser">Incluir</button>
        </b-button-group>

        <div>
            <table class="table">
                <thead>
                        <tr>
                            <th>Codigo</th>
                            <th>Nome</th>
                            <th>Observação</th>
                            <th>Ações</th>
                        </tr>
                </thead>
                <tbody>
                    <tr v-for="user in lstUsuarios" :key="user.codigo">
                        <td>{{user.codusuario}}</td>
                        <td>{{user.nome}}</td>
                        <td>{{user.obs}}</td>
                        <td>
                            <button type="button" @click="removerUsuario(user.codusuario)" class="btn btn-outline-secondary">Excluir</button>
                            <button type="button" @click="editarUsuario(user.codusuario)" class="btn btn-outline-secondary">Alterar</button>
                            <button type="button" @click="redefineSenha(user.codusuario)" class="btn btn-outline-secondary">Redefinir senha</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div>
            <b-modal id="new-user" hide-footer title="Cadastrar Usuário">
                <form >
                    <label for="codusuario">Cod Usuario</label>
                    <input type="text" name="codusuario" id="codusuario" v-model="newUser.CODUSUARIO">
                    <label for="nome">Nome</label>
                    <input type="text" name="nome" id="nome" v-model="newUser.NOME">
                    <label for="nome">Email</label>
                    <input type="text" name="email" id="email" v-model="newUser.EMAIL">
                    <div id="form-wrapper">    
                        <label for="ativo">Ativo</label>
                        <input type="checkbox" name="ativo" id="ativo" v-model="newUser.ATIVO">
                    </div>
                    <label for="perfil">Perfil</label>
                    <select name="perfil" id="perfil" v-model="newUser.CODPERFIL">
                        <option disabled value="">Selecione o perfil</option>
                        <option v-for="option in lstPerfil" :key="option.value" v-bind:value="option.value">{{option.text}}</option>
                    </select>
                    <button id="createUser" v-show="newUserButton" @click.prevent="createUsuario">Criar usuário</button>
                    <button id="updateUser" v-show="!newUserButton" @click.prevent="updateUser">Editar usuário</button>
                </form>
            </b-modal>
        </div>
    </div>
</template>

<script>
import { api } from "../service/apiservice.js"

export default {
    name: "usuario",
    data(){
        return{
            lstUsuarios: [{
                "codusuario": "",
                "nome": "",
                "senha": "",
                "ativo": false,
                "email": "",
                "obs": "",
                "codperfil": "",
                "dtcriacao": "",
                "dtalteracao": "",
                "ultimologinvalido": "",
                "ultimatentativa": ""
            }],
            lstPerfil: [],
            newUser: {
                CODUSUARIO: "",
                NOME: "",
                SENHA: "",
                ATIVO: false,
                EMAIL: "",
                OBS: "",
                CODPERFIL: "",
                DTCRIACAO: "",
                DTALTERACAO: "",
                ULTIMOLOGINVALIDO: "",
                ULTIMATENTATIVA: ""
            },
            newUserButton: true
        }
    },
    methods:{
        getUsuarios(){
            api.get("/Usuario/GetAllUser").then(r=>{
                this.lstUsuarios = r.data
            });
        },
        getPerfil(){
            api.get("/Usuario/GetAllPerfil").then(r=>{                
                this.lstPerfil = r.data;
            });
        },
        newUserModal(){
            this.newUserButton = true;
            this.newUser.CODUSUARIO = "",
            this.newUser.NOME= "",
            this.newUser.SENHA= "",
            this.newUser.ATIVO= false,
            this.newUser.EMAIL= "",
            this.newUser.OBS= "",
            this.newUser.CODPERFIL= "",
            this.newUser.DTCRIACAO= "",
            this.newUser.DTALTERACAO= "",
            this.newUser.ULTIMOLOGINVALIDO= "",
            this.newUser.ULTIMATENTATIVA= ""
            this.$bvModal.show("new-user");
        },
        createUsuario(){
            let data = {
                "CODUSUARIO": this.newUser.CODUSUARIO,
                "NOME": this.newUser.NOME,
                "SENHA": this.newUser.SENHA,
                "ATIVO": this.newUser.ATIVO,
                "EMAIL": this.newUser.EMAIL,
                "OBS": this.newUser.OBS,
                "CODPERFIL": this.newUser.CODPERFIL
            }
            api.post("/Usuario/NewUser", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao incluir o usuário, tente novamente.');
                }

                this.$toast.success('Usuário incluído com sucesso.');
                this.$bvModal.hide("new-user");
                this.getUsuarios();
            });
        },
        removerUsuario(codusuario){
            let data = {
                "codUsuario": codusuario
                }
            api.delete("/Usuario/DeleteUser", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao deletar o usuário, tente novamente.');
                }
                this.$toast.success('Usuário deletado com sucesso.');
                this.getUsuarios();
            });
        },
        editarUsuario(codUsuario){
            api.get(`/Usuario/GetUserById?codUsuario=${codUsuario}`).then(r=>{
                this.newUser.CODUSUARIO = r.data.codusuario,
                this.newUser.NOME = r.data.nome,
                this.newUser.SENHA = r.data.senha,
                this.newUser.ATIVO = r.data.ativo,
                this.newUser.EMAIL = r.data.email,
                this.newUser.OBS = r.data.obs,
                this.newUser.CODPERFIL = r.data.codperfil

                this.newUserButton = false;
                this.$bvModal.show("new-user");
            });
        },
        updateUser(){            
            let data = {
                "CODUSUARIO": this.newUser.CODUSUARIO,
                "NOME": this.newUser.NOME,
                "SENHA": this.newUser.SENHA,
                "ATIVO": this.newUser.ATIVO,
                "EMAIL": this.newUser.EMAIL,
                "OBS": this.newUser.OBS,
                "CODPERFIL": this.newUser.CODPERFIL
            }
            api.post("/Usuario/UpdateUser", data).then(r=>{
                if(r.status != 200){
                    return this.$toast.error('Ocorreu um erro ao editar o usuário, tente novamente.');
                }

                this.$toast.success('Usuário editado com sucesso.');
                this.$bvModal.hide("new-user");
                this.newUserButton = true;
                this.getUsuarios();
            });
        },
        redefineSenha(){
            
        }  
    },
    created() {
        this.getUsuarios();
        this.getPerfil();
    }
}
</script>

<style scoped>
form {
    display: grid;
    flex-wrap: wrap;
}

form button {
    max-width: 200px;
}

#perfil {
    margin-bottom: 15px;
}

#form-wrapper {
    display: flex;
    align-items: center;
}

#ativo {
    margin: 5px 0 0 15px;
}

.table, #newUser, .btn {
    margin-left: 5px;
}
</style>