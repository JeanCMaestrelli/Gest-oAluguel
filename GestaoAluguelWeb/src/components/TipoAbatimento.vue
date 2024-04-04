<template>
    <div>
        <div id="post-header">
            <button type="button" @click="openModal()" class="btn btn-outline-primary newUser">Novo</button>
            <textarea name="pesquisar" id="pesquisar" cols="30" rows="1" placeholder="Pesquisa.."></textarea>
        </div>

        <div id="main-div">
            <table class="table">
                <thead>
                        <tr>
                            <th>Código</th>
                            <th>Tipo</th>
                            <th>Descrição</th>
                        </tr>
                </thead>
                <tbody>
                    <tr v-for="tipoAbatimento in lstTipoAbatimento" :key="tipoAbatimento.codDeducao">
                        <td>{{tipoAbatimento.codDeducao}}</td>
                        <td v-if="tipoAbatimento.tipoDedAcre == 1">Acréscimo</td><td v-else>Dedução</td>
                        <td>{{tipoAbatimento.descricao}}</td>
                        <td id="btn-wrapper">
                            <button type="button" @click="removerTipoAbatimento(tipoAbatimento.codDeducao)" class="btn btn-outline-secondary">Excluir</button>
                            <button type="button" @click="openModal(tipoAbatimento.codDeducao)" class="btn btn-outline-secondary">Alterar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div>
            <b-modal id="new-edit-tipo" hide-footer title="Novo tipo de abatimento">
                <form >
                    <label for="codDeducao">Código</label>
                    <input type="number" name="codDeducao" id="codDeducao" v-model="maxCodDeducao">
                    <label for="descricao">Nome</label>
                    <input type="text" name="descricao" id="descricao" v-model="tipoAbatimento.descricao">
                    <label for="tipo">Tipo</label>
                    <select name="tipo" id="tipo" v-model="tipoAbatimento.tipoDedAcre">
                        <option v-for="option in options" :key="option.value" v-bind:value="option.value">
                            {{ option.text }}
                        </option>
                    </select>
                    <label for="obs">Observação</label>
                    <input type="text" name="obs" id="obs" v-model="tipoAbatimento.obs">

                    <button id="createTipoAbatimento" v-show="newTipoAbatimento" @click.prevent="createTipoAbatimento">Criar Tipo Abatimento</button>
                    <button id="updateTipoAbatimento" v-show="!newTipoAbatimento" @click.prevent="updateTipoAbatimento">Editar Tipo Abatimento</button>
                </form>
            </b-modal>
        </div>
    </div>
</template>

<script>
import { api } from "../service/apiservice.js"
import TipoAbatimentoModel from "../Models/tipoAbatimentoModel.js"

export default {
    name : 'TipoAbatimento',
    data(){
        return {
            lstTipoAbatimento:[{
                "codDeducao": "",
                "descricao": "",
                "tipoDedAcre": "",
                "obs": "",
                "usrCriacao": "",
                "dtCriacao": "",
                "usrAlteracao": "",
                "dtAlteracao": ""
            }],
            tipoAbatimento: new TipoAbatimentoModel,
            options:[
                {text:"Acréscimo", value: 1},
                {text:"Dedução", value: 2}
            ],
            newTipoAbatimento: true,
            maxCodDeducao: 0
        }
    },
    methods:{
        getTipoAbatimento(){
            api.get("/TipoAbatimento/GetTipoAbatimento").then(r=>{
                if(r.status == 200){
                    this.lstTipoAbatimento = r.data.data
                }
            });
        },
        createTipoAbatimento(){
            let data = {
                "CodDeducao": this.maxCodDeducao,
                "Descricao": this.tipoAbatimento.descricao,
                "TipoDedAcre": this.tipoAbatimento.tipoDedAcre,
                "Obs": this.tipoAbatimento.obs,
                "UsrCriacao": "1",
            }
            api.post("/TipoAbatimento/CreateTipoAbatimento", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao incluir o tipo de abatimento, tente novamente.');
                }

                this.$toast.success('Tipo abatimento incluído com sucesso.');
                this.$bvModal.hide("new-edit-tipo");
                this.getTipoAbatimento();
            });
        },
        updateTipoAbatimento(){
            let data = {
                "CodDeducao": this.maxCodDeducao,
                "Descricao": this.tipoAbatimento.descricao,
                "TipoDedAcre": this.tipoAbatimento.tipoDedAcre,
                "Obs": this.tipoAbatimento.obs,
                "UsrCriacao": "1",
            }
            api.post("/TipoAbatimento/UpdateTipoAbatimento", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao atualizar o tipo de abatimento, tente novamente.');
                }

                this.$toast.success('Tipo abatimento atualizado com sucesso.');
                this.$bvModal.hide("new-edit-tipo");
                this.getTipoAbatimento();
            });
        },
        removerTipoAbatimento(codDeducao){
            let data = {
                "idTipoAbatimento": parseInt(codDeducao)
                }
            api.delete("/TipoAbatimento/DeleteTipoAbatimento", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao deletar o tipo de abatimento, tente novamente.');
                }

                this.$toast.success('Tipo abatimento removido com sucesso.');
                this.getTipoAbatimento();
            });
        },
        openModal(codDeducao){
           
            if(codDeducao > 0){
                this.newTipoAbatimento = false;
                api.get(`/TipoAbatimento/GetTipoAbatimento?codDeducao=${codDeducao}`).then(r=>{
                    if(r.status == 200){
                        this.tipoAbatimento = new TipoAbatimentoModel;
                        let item = r.data.data[0];
                        this.maxCodDeducao = item.codDeducao;
                        this.tipoAbatimento.descricao = item.descricao;
                        this.tipoAbatimento.tipoDedAcre = item.tipoDedAcre;
                        this.tipoAbatimento.obs = item.obs;
                        this.$bvModal.show("new-edit-tipo");
                    }
                });
            }else{
                api.get("/TipoAbatimento/GetMaxCodDeducao").then(r=>{
                    if(r.status == 200){
                        this.tipoAbatimento = new TipoAbatimentoModel;
                        this.maxCodDeducao = r.data.data[0] + 1;
                        this.$bvModal.show("new-edit-tipo");
                    }
                });
                
            }
        }
    },
    created() {
        this.getTipoAbatimento();
    }
}
</script>

<style>
form {
    display: grid;
    flex-wrap: wrap;
}

form button {
    max-width: 300px;
}

#post-header, #main-div {
    display: flex;
    margin-left: 10px;
    margin-right: 10px;
    justify-content: space-between;
}

#btn-wrapper button {
    margin-left: 7px;
}
</style>