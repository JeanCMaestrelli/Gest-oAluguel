<template>
    <div>
        <div id="post-header" >
            <router-link to="/ContratoAluguelfixo" class="btn btn-outline-primary" tag="button">Novo</router-link>
            <textarea name="pesquisar" id="pesquisar" cols="30" rows="1" placeholder="Pesquisa.."></textarea>
        </div>

        <div id="main-div">
            <table class="table">
                <thead>
                        <tr>
                            <th>Unidade</th>
                            <th>Data Inicial</th>
                            <th>Data Final</th>
                            <th>Status</th>
                            <th>Modalidade</th>
                            <th>Ações</th>
                        </tr>
                </thead>
                <tbody>
                    <tr v-for="contrato in lstContratos" :key="contrato.idContrato">
                        <td>{{contrato.nome}}</td>
                        <td>{{contrato.dataInicio | formatDate}}</td>
                        <td>{{contrato.dataFim | formatDate}}</td>
                        <td v-if="contrato.statusContrato === '1'">Ativo</td>
                        <td v-else-if="contrato.statusContrato === '2'">Finalizado</td>
                        <td v-else-if="contrato.statusContrato === '3'">Pausado</td>
                        <td v-else-if="contrato.statusContrato === '4'">Cancelado</td>
                        <td v-if="contrato.modContrato === 1">Aluguel Fixo</td>
                        <td>
                            <button type="button" @click="editarContrato(contrato)" class="btn btn-outline-secondary">Editar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</template>

<script>
import { api } from "../service/apiservice.js"

export default {
    name: "Contratos",
    data(){
        return {
            lstContratos: []
        }
    },
    methods:{
        getContratos(){
            api.get("/Contrato/GetContract").then(r=>{
                if(r.status == 200){
                    this.lstContratos = r.data.data
                }
            });
        },
        editarContrato(contrato){
            api.get("/Contrato/GetContract", contrato).then(r=>{
                if(r.status == 200){
                    this.$router.push({ path: '/editarContrato/' + contrato.idContrato })
                }
            });
        }
    },
    created(){
        this.getContratos();
    }
}
</script>

<style>
#post-header, #main-div  {
    display: flex;
    margin-left: 10px;
    margin-right: 10px;
}
</style>