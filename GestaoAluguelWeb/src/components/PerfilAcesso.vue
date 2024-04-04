<template>
    <div>
        <table class="table">
            <thead>
                    <tr>
                        <th>Codigo</th>
                        <th>Descrição</th>
                    </tr>
            </thead>
            <tbody>
                <tr v-for="perfilAcesso in lstPerfilAcesso" :key="perfilAcesso.CODPERFIL">
                    <td>{{perfilAcesso.codperfil}}</td>
                    <td>{{perfilAcesso.descricao}}</td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script>
import { api } from "../service/apiservice.js"

export default {
    name: "perfilAcesso",
    data() {
        return{
            lstPerfilAcesso: [{
                "codperfil": "",
                "descricao": ""
            }]
        }
    },
    methods:{
        getPerfilAcesso(){
            api.get("/PerfilAcesso/Index").then(r=>{
                this.lstPerfilAcesso = r.data
            });
        }
    },
    created(){
        this.getPerfilAcesso();
    }

}
</script>

<style>
.table {
    margin-left: 5px;
}
</style>