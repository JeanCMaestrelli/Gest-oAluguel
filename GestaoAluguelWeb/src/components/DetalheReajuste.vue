<template>
    <div>
        <div id="main" v-show="detail">
            <b-button-group>
                <button type="button" id="new" @click="addNewReadjustment" class="btn btn-outline-primary">Novo</button>
            </b-button-group>

            <div>
                <table class="table">
                    <thead>
                            <tr>
                                <th>Data Reajuste</th>
                                <th>Índice utilizado</th>
                                <th>Percentual utilizado</th>
                                <th>Responsável</th>
                                <th>Observação</th>
                                <th>Ações</th>
                            </tr>
                    </thead>
                    <tbody>
                        <tr v-for="(histReadjust, index) in lstHistReadjust" :key="histReadjust.idContrato">
                            <td>{{histReadjust.dataReajuste | formatDate}}</td>
                            <td>{{histReadjust.codIndice}}</td>
                            <td>{{histReadjust.percentual}}%</td>
                            <td>{{histReadjust.obs}}</td>
                            <td>{{histReadjust.obs}}</td>
                            <td>
                                <button v-show="index === 0" type="button" class="btn btn-sm" @click="deleteReajuste(histReadjust)"><b-icon icon="trash" scale="1"></b-icon></button>
                                <button type="button" class="btn btn-sm" name="histReajusteFaixa" @click="exibirDetalhesFaixa(histReadjust)"><b-icon icon="chat-left-dots" scale="1"></b-icon></button>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
        <div id="new" v-show="!detail">
            <b-button-group>
                <button type="button" id="detail" @click="listDetail" class="btn btn-outline-primary">Detalhe</button>
            </b-button-group>
            <form>
                <div id="linha" class="row-wrapper">
                    <div class="labelform">
                        <label for="dtReajuste">Data Reajuste</label>
                        <input type="date" name="dtReajuste" id="dtReajuste" v-model="reajuste.dataReajuste">
                    </div>
                    <div class="labelform">
                        <label for="index">Índice</label>
                        <select name="indReajuste" id="indReajuste" v-model="reajuste.codIndice">
                            <option selected disabled value="">Selecione o índice</option>
                            <option v-for="option in lstIndice" :key="option.simbolo" v-bind:value="option.simbolo">{{option.simbolo}}</option>
                        </select>
                    </div>
                    <div class="labelform">
                        <label for="percent">Percentual</label>
                        <input type="number" name="percent" id="percent" v-model="reajuste.percent">
                    </div>
                </div>
                <label for="obs">Observação</label>
                <input type="text" name="obs" id="obs" v-model="reajuste.obs">

                <button id="createReadjustment" @click.prevent="salvarReajuste">Salvar</button>
            </form>
        </div>
        <div>
            <b-modal id="readjustment-detail-faixa" size="lg" hide-footer title="Detalhe Reajuste Faixa">                
                <DetalheReajusteFaixa :historicoReajusteFaixa="lstDetailReajusteFaixa" />
            </b-modal>
        </div>
    </div>
</template>

<script>
import { api } from "../service/apiservice.js"
import DetalheReajusteFaixa from "../components/DetalheReajusteFaixa.vue"

export default {
    props:{
        contrato:{
            type: String,
            default: null
        }
    },
    components: {
        DetalheReajusteFaixa
    },
    name: 'DetalheReajuste',
    data(){
        return{
            detail: true,
            reajuste: [{
                dataReajuste: "",
                codIndice: "",
                percent: 0,
                obs: "",
                codContrato: ""
            }],
            lstHistReadjust:[{
                codColigada: 0,
                codIndice: "",
                dataReajuste: "",
                idContrato: 0,
                obs: "",
                percentual: 0,
                valorFixo: 0,
                valorMinimo: 0
            }],
            lstHistReadjustFaixa:[{
                dataReajuste: "",
                historicoReajusteFaixas: [{
                    codColigada: 0,
                    dataReajuste: "",
                    final: 0,
                    idContrato: 0,
                    idFaixa: 0,
                    inicial: 1,
                    percentual: 0
                }]
            }],
            lstIndice: [],
            lstDetailReajusteFaixa:[]
        }
    },
    methods:{
        addNewReadjustment(){
            this.detail = false;
        },
        listDetail(){
            this.detail = true;
        },
        salvarReajuste(){
            let data = {
                "dataReajuste": this.reajuste.dataReajuste,
                "codIndice": this.reajuste.codIndice,
                "percentual": this.reajuste.percent,
                "obs": this.reajuste.obs,
                "idContrato": this.contrato
            }
            api.post("/Reajuste/NewReadjustment", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao incluir o reajuste, tente novamente.');
                }else{
                    this.$toast.success('Reajuste salvo com sucesso.');
                    this.getAllReajustByContract();
                    this.detail = true;
                }
            })
        },
        deleteReajuste(histReadjust){
            let data = {
                "dataReajuste": histReadjust.dataReajuste,
                "idContrato": histReadjust.idContrato
            }
            api.delete("/Reajuste/DeleteReadjustment", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao deletar o reajuste, tente novamente.');
                }else{
                    this.$toast.success('Reajuste deletado com sucesso.');
                }
                
            });
        },
        getAllReajustByContract(){
            let data = {
                "idContrato": this.contrato
            }
            api.get("/Reajuste/GetAllReadjust", data).then(r=>{
                if(r.status == 200){
                    this.lstHistReadjust = r.data.data;   
                }
            });
        },
        getAllIndice(){
            api.get("/Helper/GetAllMoeda").then(r=>{
                if(r.status == 200){
                    this.lstIndice = r.data.data
                }
            });
        },
        exibirDetalhesFaixa(historicoReajuste){
            let data = {
                "idContrato": this.contrato,
                "histReadjuste": historicoReajuste.dataReajuste
            }
            api.get("/Reajuste/GetAllReadjustFaixa", data).then(r=>{
                if(r.status == 200){
                    this.lstDetailReajusteFaixa = r.data.data; 
                    this.$bvModal.show("readjustment-detail-faixa");  
                }
            });            
        }
    },
    created(){
        this.getAllReajustByContract();
        this.getAllIndice();
    }
}
</script>

<style scoped>
.row-wrapper {
    display: grid;
    grid-template-columns: 33% 33% 33%;
    margin: 10px 0px;
    align-items: center;
}

.labelform {
    display: flex;
    flex-direction: column;
}

#new {
    margin-right: 4px;
}
</style>