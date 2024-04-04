<template>
    <div>
        <div id="postHeader">
            <textarea name="pesquisar" id="pesquisar" cols="30" rows="1" placeholder="Pesquisa.."></textarea>
        </div>

        <div>
            <table class="table">
                <thead>
                        <tr>
                            <th>Código</th>
                            <th>Nome</th>
                            <th>Descrição</th>
                        </tr>
                </thead>
                <tbody>
                    <tr v-for="modeloContrato in lstModalidadeContratos" :key="modeloContrato.ModContrato">
                        <td>{{modeloContrato.modContrato}}</td>
                        <td>{{modeloContrato.descricao}}</td>
                        <td>{{modeloContrato.obs}}</td>
                        <td>
                            <button type="button" @click="removerContrato(modeloContrato.modContrato)" class="btn btn-outline-secondary">Excluir</button>
                            <button type="button" @click="editContract(modeloContrato)" class="btn btn-outline-secondary">Alterar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div>
            <b-modal id="edit-contract" hide-footer title="Editar modalidade contrato">
                <form >
                    <label for="modContrato">Cod Usuario</label>
                    <input type="text" name="modContrato" id="modContrato" v-model="modContrato.modContrato">
                    <label for="descricao">Nome</label>
                    <input type="text" name="descricao" id="descricao" v-model="modContrato.descricao">
                    <label for="obs">Observação</label>
                    <input type="text" name="obs" id="obs" v-model="modContrato.obs">

                    <button id="updateContract" @click.prevent="updateContract">Editar modalidade contrato</button>
                </form>
            </b-modal>
        </div>
    </div>
</template>

<script>
import { api } from "../service/apiservice.js"

export default {
    name : 'ModeloContratos',
    data(){
        return {
            lstModalidadeContratos:[{
                "modContrato": "",
                "descricao": "",
                "tipo": "",
                "obs": "",
                "usrCriacao": "",
                "dtCriacao": "",
                "usrAlteracao": "",
                "dtAlteracao": ""
            }],
            modContrato:{
                "modContrato": "",
                "descricao": "",
                "obs": "",
            }
        }
    },
    methods: {
        getModelosContrato(){
            api.get("/ModeloContratos/GetAllModeloContratos").then(r=>{
                if(r.status == 200){
                    this.lstModalidadeContratos = r.data.data
                }
            });
        },
        editContract(modeloContrato){
            this.modContrato.modContrato = modeloContrato.modContrato;
            this.modContrato.descricao = modeloContrato.descricao;
            this.modContrato.obs = modeloContrato.obs;
            this.$bvModal.show("edit-contract");
        },
        removerContrato(modContrato){
            let data = {
                "modContrato": modContrato
            };
            api.delete("/ModeloContratos/DeleteModeloContrato", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao deletar a modalidade de contrato, tente novamente.');
                }

                this.getModelosContrato();
            });
        },
        updateContract(){
            let data = {
                "Descricao": this.modContrato.descricao,
                "Obs": this.modContrato.obs,
                "ModContrato": this.modContrato.modContrato
            }
            api.post("/ModeloContratos/UpdateContrato", data).then(r=>{
                if(r.status != 200){
                    return this.$toast.error('Ocorreu um erro ao editar a modalidade de contrato, tente novamente.');
                }

                this.$toast.success('Modalidade de contrato editada com sucesso.');
                this.$bvModal.hide("edit-contract");
                this.getModelosContrato();
            });
        }
    },
    created() {
        this.getModelosContrato();
    }
}
</script>

<style>
form {
    display: grid;
    flex-wrap: wrap;
}

form button {
    max-width: 200px;
    margin-top: 10px;
}

.table {
    margin-left: 5px;
}

#postHeader {
    display: flex;
    margin-left: 10px;
    margin-right: 10px;
    justify-content: right;
}
</style>