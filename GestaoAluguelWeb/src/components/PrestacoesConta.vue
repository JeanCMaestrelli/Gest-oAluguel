<template>
    <div>
        <div id="titulo" class="mx-auto" style="width: 20%;">
            <h2>Prestação de Contas</h2>
        </div>
        <div id="post-header" >
            <router-link to="/EditarPrestacoesConta" class="btn btn-outline-primary" tag="button">Novo</router-link>
            <textarea name="pesquisar" id="pesquisar" cols="30" rows="1" placeholder="Pesquisa.."></textarea>
        </div>

        <div id="main-div">
            <table class="table">
                <thead>
                        <tr>
                            <th>Empreendimentos</th>
                            <th>Mês Ref</th>
                            <th>Valor</th>
                            <th>Status</th>
                            <th>Ações</th>
                        </tr>
                </thead>
                <tbody>
                    <tr v-for="Prestacao in lstPrestacoes" :key="Prestacao.idContrato">
                        <td>{{Prestacao.nome}}</td>
                        <td>{{Prestacao.dataInicio | formatDate}}</td>
                        <td>{{Prestacao.dataFim | formatDate}}</td>
                        <td v-if="Prestacao.statusContrato === '1'">Ativo</td>
                        <td v-else-if="Prestacao.statusContrato === '2'">Finalizado</td>
                        <td v-else-if="Prestacao.statusContrato === '3'">Pausado</td>
                        <td v-else-if="Prestacao.statusContrato === '4'">Cancelado</td>
                        <td v-if="Prestacao.modContrato === 1">Aluguel Fixo</td>
                        <td>
                            <button type="button" @click="editarPrestacaoContas(Prestacao)" class="btn btn-outline-secondary">Editar</button>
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
      name: 'PrestacoesConta',
      data(){
        return {
            lstPrestacoes: []
        }
    },
    methods:{
        getPrestacaoContas(){
            api.get("/PrestacaoContas/GetAllPrestacaoContas").then(r=>{
                if(r.status == 200){
                    this.lstPrestacoes = r.data.data
                }
            });
        },
        editarPrestacaoContas(Prestacao){
            api.get("/Contrato/GetContract", Prestacao).then(r=>{
                if(r.status == 200){
                    this.$router.push({ path: '/editarPrestacaoContas/' + Prestacao.idContrato })
                }
            });
        }
    },
    created(){
        this.getPrestacaoContas();
    }
  }
  </script>
  
  <style>
  
  </style>