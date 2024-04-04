<template>
  <div id="main">
        <form>
            <label for="novoContrato">
                <div id="gridContainer">
                    <div> Novo Contrato</div>
                    <br>
                    <div id="linha1" class="row-wrapper">
                            <div class="labelform">
                                <label for="modalidadesContrato">Modalidade do Contrato</label>
                                <select name="modalidadesContrato" id="modalidadesContrato" v-model="contrato.modContrato">
                                    <option selected value="">Selecione a modalidade</option>
                                    <option v-for="option in lstModalidadeContrato" :key="option.modContrato" v-bind:value="option.modContrato">{{option.descricao}}</option>
                                </select>
                            </div>

                            <div class="labelform">
                                <label for="coligada">Coligada</label>
                                <select name="coligada" id="coligada" v-model="contrato.codColigada" @change="getUnidadeByColigada($event); getTipoDocumentoByColigada($event)">
                                    <option selected value="">Selecione a coligada</option>
                                    <option v-for="option in lstColigadas" :key="option.codColigada" v-bind:value="option.codColigada">{{option.codColigada + "-" + option.nome}}</option>
                                </select>
                            </div>
                            
                            <div class="labelform">
                                <label for="unidade">Unidade</label>
                                <select name="unidade" id="unidade" v-model="contrato.codFilial">
                                    <option disabled selected value="">Selecione a unidade</option>
                                    <option v-for="option in lstFilial" :key="option.codFilial" v-bind:value="option.codFilial">{{option.codFilial + "-" + option.nomeFantasia}}</option>
                                </select>
                            </div>
                            
                            <div class="labelform">
                                <label for="dtInicio">Data Início</label>
                                <input id="dtInicio" type="date" v-model="contrato.dataInicio">
                            </div>
                            
                            <div class="labelform">
                                <label for="dtFim">Data Fim</label>
                                <input id="dtFim" type="date" v-model="contrato.dataFim">
                            </div>
                    </div>
                
                    <div id="linha2" class="row-wrapper">

                        <div class="labelform">
                            <label for="nroContrato">Número Contrato</label>
                            <input id="nroContrato" type="text" v-model="contrato.numeroContrato">
                        </div>

                        <div class="labelform">
                            <label for="indReajuste">Índice Reajuste</label>
                            <select name="indReajuste" id="indReajuste" v-model="contrato.codIndiceReaj">
                                <option selected disabled value="">Selecione o índice</option>
                                <option v-for="option in lstMoeda" :key="option.simbolo" v-bind:value="option.simbolo">{{option.simbolo}}</option>
                            </select>
                        </div>

                        <div class="labelform">
                            <label for="dtBase">Data Base</label>
                            <input id="dtBase" type="date" v-model="contrato.dataBase">
                        </div>

                        <div class="labelform">
                            <label for="vlrFixo">Valor Fixo</label>
                            <money id="vlrFixo" type="text" placeholder="R$ 0,00" v-model="contrato.valorFixo"></money>
                        </div>

                        <div class="labelform">
                            <label for="vlrMinFaixa">Valor Mínimo - Faixa</label>
                            <money id="vlrMinFaixa" type="text" placeholder="R$ 0,00" v-model="contrato.valorMinimo"></money>
                        </div>
                    </div>

                    <div id="linha3" class="row-wrapper">
                        <div class="labelform">
                            <label for="alqImposto">Alíquota Imposto</label>
                            <input id="alqImposto" type="text" placeholder="0,00%" v-model="contrato.aliquotaImposto">
                        </div>
 
                        <div class="labelform">
                            <label for="centroCustoPessoal">Centro Custo - Pessoal</label>
                            <select name="centroCustoPessoal" id="centroCustoPessoal" v-model="contrato.codCCusto">
                                <option disabled selected value="">Selecione o centro de custo</option>
                                <option v-for="option in lstUnidade" :key="option.codcCusto" v-bind:value="option.codcCusto">{{option.codcCusto + "-" + option.nome}}</option>
                            </select>
                        </div>

                        <div class="labelform">
                            <label for="diaVencimento">Dia Vencimento</label>
                            <input id="diaVencimento" type="text" v-model="contrato.diaVencimento">
                        </div>

                        <div class="labelform">
                            <label for="naturezaFinanceira">Natureza Financeira</label>
                            <select name="naturezaFinanceira" id="naturezaFinanceira" v-model="contrato.codTbOrcamento">
                                <option disabled selected value="">Selecione a natureza financeira</option>
                                <option v-for="(option, index) in lstNaturezaFinanceira" :key="index" v-bind:value="option.codtbOrcamento">{{option.descricao}}</option>
                            </select>
                        </div>

                        <div class="labelform">
                            <label for="tipoDocumento">Tipo de Documento</label>
                            <select name="tipoDocumento" id="tipoDocumento" v-model="contrato.codTdo">
                                <option disabled selected value="">Selecione o tipo de documento</option>
                                <option v-for="option in lstTipoDocumento" :key="option.codTdo" v-bind:value="option.codTdo">{{option.descricao}}</option>
                            </select>
                        </div>
                    </div>

                    <div id="linha4" class="row-wrapper">
                        <div class="labelform">
                            <label for="statusContrato">Status Contrato</label>
                            <select name="statusContrato" id="statusContrato" v-model="contrato.statusContrato">
                                <option value="1">Ativo</option>
                                <option value="2">Finalizado</option>
                                <option value="3">Pausado</option>
                                <option value="4">Cancelado</option>
                            </select>
                        </div>
                    </div>

                    <div id="gridWrapper">
                        <div id="locadorGrid">
                            <div class="titulo">
                                <span>Locador</span>
                                <span><button type="button" @click="addLocador"><b-icon icon="plus" scale="2" variant="success"></b-icon></button></span>
                            </div>
                            <table class="gridTable">
                                <tr>
                                    <th>Locador</th>
                                    <th>Participação</th>
                                    <th>Número Vagas</th>
                                </tr>
                                <tr v-for="locador in lstLocadorSelected" :key="locador.id">
                                    <td><input type="text" readonly v-model="locador.nomeFantasia" ></td>
                                    <td><input type="number" v-model="locador.percentual" min="0"></td>
                                    <td><input type="number" v-model="locador.nroVagas" value="0"></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td>{{getSomaParticipacao()}}</td>
                                    <td></td>
                                </tr>
                            </table>                   
                        </div>
                        <div id="faixaFaturamentoGrid">
                            <div class="titulo">
                                <span>Faixa de Faturamento</span>
                                <span><button type="button" @click="addNewFaixaFaturamento()"><b-icon icon="plus" scale="2" variant="success"></b-icon></button></span>
                            </div>
                            <table class="gridTable">
                                <tr>
                                    <th>Faixa</th>
                                    <th>De</th>
                                    <th>Até</th>
                                    <th>%</th>
                                </tr>
                                <tr v-for="faixaFaturamento in lstFaixaFaturamento" :key="faixaFaturamento.id">
                                    <td><input type="text" v-model="faixaFaturamento.Faixa" placeholder="Nível"></td>
                                    <td><money type="text" v-model="faixaFaturamento.ValorInicial" placeholder="R$ 0,00"></money></td>
                                    <td><money type="text" v-model="faixaFaturamento.ValorFinal" placeholder="R$ 0,00"></money></td>
                                    <td><input type="text" v-model="faixaFaturamento.Porcentagem" placeholder="0%"></td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div id="tabsWrapper">
                        <div class="tabs">
                            <a v-on:click="activetab=1" v-bind:class="[ activetab === 1 ? 'active' : '' ]">Receita</a>
                            <a v-on:click="activetab=2" v-bind:class="[ activetab === 2 ? 'active' : '' ]">Custo Operacional</a>
                            <a v-on:click="activetab=3" v-bind:class="[ activetab === 3 ? 'active' : '' ]">Deduções/Acréscimos</a>
                        </div>

                        <div class="content">                        
                            <div v-if="activetab === 1" class="tabcontent">                            
                                <b-button size="sm" squared variant="outline-secondary" @click="getReceita()"><b-icon icon="plus" scale="2" variant="success"></b-icon></b-button>
                                <b-button size="sm" squared variant="outline-secondary"><b-icon icon="x" scale="2" variant="danger"></b-icon></b-button>
                                <table id="tabContent">
                                    <tr>
                                        <th>Conta</th>
                                        <th>Reduzido</th>
                                        <th>Nome</th>
                                    </tr>

                                    <tr v-for="receita in lstReceitaSelected" :key="receita.codConta">
                                        <td>{{receita.codConta}}</td>
                                        <td>{{receita.reduzido}}</td>
                                        <td>{{receita.descricao}}</td>
                                    </tr>
                                </table>
                            </div>
                            <div v-if="activetab === 2" class="tabcontent">
                                <b-button size="sm" squared variant="outline-secondary"  @click="getCustoOperacional()"><b-icon icon="plus" scale="2" variant="success"></b-icon></b-button>
                                <b-button size="sm" squared variant="outline-secondary"><b-icon icon="x" scale="2" variant="danger"></b-icon></b-button>
                                <table id="tabContent">
                                    <tr>
                                        <th>Conta</th>
                                        <th>Reduzido</th>
                                        <th>Nome</th>
                                        <th>Classificação</th>
                                    </tr>

                                    <tr v-for="custoOperacional in lstCustoOperacionalSelected" :key="custoOperacional.codConta">
                                        <td>{{custoOperacional.codConta}}</td>
                                        <td>{{custoOperacional.reduzido}}</td>
                                        <td>{{custoOperacional.descricao}}</td>
                                        <td></td>
                                    </tr>
                                </table>
                            </div>
                            <div v-if="activetab === 3" class="tabcontent">
                                <b-button size="sm" squared variant="outline-secondary" @click="getTipoAbatimento()"><b-icon icon="plus" scale="2" variant="success"></b-icon></b-button>
                                <b-button size="sm" squared variant="outline-secondary"><b-icon icon="x" scale="2" variant="danger"></b-icon></b-button>
                                <table id="tabContent">
                                    <tr>
                                        <th>Deduções/Acréscimos</th>
                                        <th>Tipo</th>
                                        <th>R$</th>
                                        <th>Observação</th>
                                        <th>Onde Descontar</th>
                                    </tr>

                                    <tr v-for="tipoAbatimento in lstTipoAbatimentoSelected" :key="tipoAbatimento.codDeducao">
                                        <td>{{tipoAbatimento.descricao}}</td>
                                        <td v-if="tipoAbatimento.tipoDedAcre == 1">Acréscimo</td><td v-else>Dedução</td>
                                        <td><money type="text" v-model="tipoAbatimento.valor"></money></td>
                                        <td><input type="text" v-model="tipoAbatimento.observacoes"></td>
                                        <td><input type="text" v-model="tipoAbatimento.local"></td>
                                    </tr>

                                    
                                </table>
                            </div>
                        </div>
                    </div>
                    

                    <div id="linha7">
                        Observações
                    </div>

                    <div id="linha8">
                        <input type="text" name="Observações" id="observacoes" v-model="contrato.obs">
                        <input type="button" id="btnPrestacaoContas" value="Prestação de Contas">
                        <input type="button" id="btnReajustes" @click="exibirReajuste()" value="Reajustes">
                    </div>

                    <div id="linha9">
                        <input type="button" id="btnCancelar" value="Cancelar">
                        <input type="button" id="btnSalvar" value="Salvar" @click="salvarContrato()">
                    </div>

                </div>
            </label>
        </form>

        <div>
            <b-modal id="add-DeducoesAcrescimos" size="lg" hide-footer title="Deduções/Acréscimos">
                <Grid :data="lstTipoAbatimento" 
                        @updateselected="lstTipoAbatimentoSelected = $event" 
                        :fields="[ {key: 'select', label: 'Selecionar'},'codDeducao','tipoDedAcre','descricao']"
                        :filterField="['descricao']"/>
            </b-modal>
        </div>

        <div>
            <b-modal id="add-receita" size="lg" hide-footer title="Adicionar receita">
                <Grid :data="lstReceita" 
                        @updateselected="lstReceitaSelected = $event" 
                        :fields="[ {key: 'select', label: 'Selecionar'},'codConta','reduzido','descricao']"
                        :filterField="['codConta']"/>
            </b-modal>
        </div>

        <div>
            <b-modal id="add-custoOperacional" size="lg" hide-footer title="Adicionar custo operacional">
                <Grid :data="lstCustoOperacional" 
                        @updateselected="lstCustoOperacionalSelected = $event" 
                        :fields="[ {key: 'select', label: 'Selecionar'},'codConta','reduzido','descricao']"
                        :filterField="['codConta']"/>
            </b-modal>
        </div>

        <div>
            <b-modal id="add-Locador" size="lg" hide-footer title="Procurar locador">                
                <div>
                    <table class="table">
                        <thead>
                                <tr>
                                    <th>Selecionar</th>
                                    <th>CodCfo</th>
                                    <th>Nome</th>
                                    <th>CGC/CFO</th>
                                </tr>
                        </thead>
                        <tbody>
                            <tr v-for="locador in lstLocador" :key="locador.cgcCfo">
                                <td><input type="checkbox" v-model="locador.checked" @click="addLocadorSelect(locador)"></td>
                                <td>{{locador.codCfo}}</td>
                                <td>{{locador.nomeFantasia}}</td>
                                <td>{{locador.cgcCfo}}</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </b-modal>
        </div>

        <div>
            <b-modal id="readjustment-detail" size="lg" hide-footer title="Detalhe Reajuste">                
                <DetalheReajuste :contrato="this.idContratoEditar"/>
            </b-modal>
        </div>
      </div>
</template>

<script>
import { api } from "../service/apiservice.js"
import Grid from "./Grid.vue"
import DetalheReajuste from "./DetalheReajuste.vue"

export default {
    name: "editarContrato",
    components:{
        Grid,
        DetalheReajuste
    },
    props:[
        "idContratoEditar"
    ],
    data () {
        return {
            activetab: 1,
            lstModalidadeContrato: [],
            lstColigadas: [],
            lstUnidade: [],
            lstFilial: [],
            lstMoeda: [],
            lstNaturezaFinanceira: [],
            lstTipoDocumento: [],
            lstTipoAbatimento:[],
            lstTipoAbatimentoSelected:[],
            lstFaixaFaturamento: [],
            lstLocador: [],
            lstLocadorSelected: [],
            lstReceita: [],
            lstReceitaSelected: [],
            lstCustoOperacional: [],
            lstCustoOperacionalSelected: [],
            txtPesquisa: "",
            qtdeLocador: 0,
            contrato: [],
            loading_sources: true
        }
    },
    methods: {
        getContrato(){
            api.get("/Contrato/GetContract", {idContrato: this.idContratoEditar}).then(r=>{
                if(r.status == 200){
                    let codColigada = r.data.data.find((element) => element.idContrato == this.idContratoEditar).codColigada;
                    this.getUnidadeByColigada(codColigada);
                    this.getTipoDocumentoByColigada(codColigada);
                    this.contrato = r.data.data.find((element) => element.idContrato == this.idContratoEditar);
                    
                    api.get("/Contrato/GetLocadorContract", {idContrato: this.idContratoEditar}).then(r=>{
                        if(r.status == 200){                            
                            for (let index = 0; index < r.data.data.length; index++) {
                                this.lstLocadorSelected.push(r.data.data[index])
                            }
                        }
                    })

                    api.get("/Contrato/GetFaixaFaturamentoContract", {idContrato: this.idContratoEditar}).then(r=>{
                        if(r.status == 200){                            
                            for (let index = 0; index < r.data.data.length; index++) {
                                let data = {
                                    "Id": this.lstFaixaFaturamento.length + 1,
                                    "Faixa": 'Nível ' + (this.lstFaixaFaturamento.length + 1),
                                    "ValorInicial": r.data.data[index].valorInicial,
                                    "ValorFinal": r.data.data[index].valorFinal,
                                    "Porcentagem": r.data.data[index].porcentagem
                                }
                                this.lstFaixaFaturamento.push(data)
                            }
                        }
                    })

                    api.get("/Contrato/GetValoresAdicionaisContract", {idContrato: this.idContratoEditar}).then(r=>{
                        if(r.status == 200){                            
                            for (let index = 0; index < r.data.data.length; index++) {                              
                                this.lstTipoAbatimentoSelected.push(r.data.data[index])
                            }
                        }
                    })

                    api.get("/Contrato/GetOrigemContabilContract", {idContrato: this.idContratoEditar}).then(r=>{
                        if(r.status == 200){                            
                            for (let index = 0; index < r.data.data.length; index++) {
                                if(r.data.data[index].tipo == 1){
                                    this.lstReceitaSelected.push(r.data.data[index])
                                }else{
                                    this.lstCustoOperacionalSelected.push(r.data.data[index])                                    
                                }
                                    
                            }
                        }
                    })
                }
            });
        },
        getModelosContrato(){
            api.get("/ModeloContratos/GetAllModeloContratos").then(r=>{
                if(r.status == 200){
                    this.lstModalidadeContrato = r.data.data
                }
            });
        },
        getAllColigada(){
            api.get("/Helper/GetAllColigada").then(r=>{
                if(r.status == 200){
                    this.lstColigadas = r.data.data
                }
            });
        },
        getUnidadeByColigada(codColigada){
            let data = {
                "codColigada": codColigada
            }
            api.get("/Helper/GetUnidadeByColigada", data).then(r=>{
                if(r.status == 200){
                    this.lstUnidade = r.data.data
                }
            });
            api.get("/Helper/GetFilialByColigada", data).then(r=>{
                if(r.status == 200){
                    this.lstFilial = r.data.data
                }
            });
        },
        getTipoDocumentoByColigada(codColigada){
            let data = {
                "codColigada": codColigada
            }
            api.get("/Helper/GetTipoDocumentoByColigada", data).then(r=>{
                if(r.status == 200){
                    this.lstTipoDocumento = r.data.data
                }
            });
        },        
        getAllMoeda(){
            api.get("/Helper/GetAllMoeda").then(r=>{
                if(r.status == 200){
                    this.lstMoeda = r.data.data
                }
            });
        },
        getAllNaturezaFinanceira(){
            api.get("/Helper/GetAllNaturezaFinanceira").then(r=>{
                if(r.status == 200){
                    this.lstNaturezaFinanceira = r.data.data
                }
            });
        },
        getTipoAbatimento(){
            api.get("/TipoAbatimento/GetTipoAbatimento").then(r=>{
                if(r.status == 200){
                    this.lstTipoAbatimento = r.data.data
                    this.$bvModal.show("add-DeducoesAcrescimos");
                }
            });
        },
        getReceita(){
            this.$bvModal.show("add-receita");
        },
        getCustoOperacional(){
            this.$bvModal.show("add-custoOperacional");
        },        
        addNewFaixaFaturamento(){
            let data = {
                "Id": this.lstFaixaFaturamento.length + 1,
                "Faixa": 'Nível ' + (this.lstFaixaFaturamento.length + 1),
                "ValorInicial": null,
                "ValorFinal": null,
                "Porcentagem": null
            }
            
            this.lstFaixaFaturamento.push(data);
        },
        addLocador(){
            this.getAllLocador();            
        },
        getAllLocador(){
            api.get("/Helper/GetAllLocador").then(r=>{
                if(r.status == 200){
                    this.lstLocador = r.data.data.slice(0,400);
                    this.qtdeLocador = r.data.data.length;                    
                    
                    const intersection = this.getDifference(this.lstLocador,this.lstLocadorSelected)
                    if(intersection.length > 0){
                        intersection.forEach(element => {
                            this.lstLocador.map(obj => {
                                if (obj.codCfo === element.codCfo) {
                                    obj.checked = true;
                                }
                                return obj;
                            });
                        });                
                    }
                    this.$bvModal.show("add-Locador");                    
                }
            });
        },
        getDifference(array1, array2) {
            return array1.filter(object1 => {
                return array2.some(object2 => {
                return object1.codCfo === object2.codCfo;
                });
            });
        },
        getAllConta(){
            api.get("/Helper/GetAllConta").then(r=>{
                if(r.status == 200){
                    this.lstReceita = r.data.data;
                    this.lstCustoOperacional = r.data.data;                 
                }
            });
        },
        getSomaParticipacao(){                    
            if(this.lstLocadorSelected.length == 0){
                return 0;
            }else{
                let sum = 0;
                this.lstLocadorSelected.forEach(function(item){
                    if(item.percentual){
                        sum = (sum + parseInt(item.percentual));
                    }
                });
                return sum;
            }
        },
        salvarContrato(){
            if(this.getSomaParticipacao() !== 100){
                this.$toast.error('A soma das participações deve ser igual a 100.');
                return;
            }
            
            let data = {
                "modContrato": this.contrato.modContrato,
                "codColigada": this.contrato.codColigada,
                "codCCusto": this.contrato.codCCusto,
                "dataInicio": this.contrato.dataInicio,
                "dataFim": this.contrato.dataFim,
                "numeroContrato": this.contrato.numeroContrato,
                "codIndiceReaj": this.contrato.codIndiceReaj,
                "dataBase": this.contrato.dataBase,
                "valorFixo": this.contrato.valorFixo,
                "valorMinimo": this.contrato.valorMinimo,
                "aliquotaImposto": this.contrato.aliquotaImposto,
                "codCCustoPessoal": this.contrato.codCCustoPessoal,
                "diaVencimento": this.contrato.diaVencimento, 
                "codTbOrcamento": this.contrato.codTbOrcamento,
                "codTdo": this.contrato.codTdo,
                "lstLocador": this.lstLocadorSelected,
                "lstFaixaFaturamento": this.lstFaixaFaturamento,
                "lstReceita": this.lstReceitaSelected, 
                "lstCustoOperacional": this.lstCustoOperacionalSelected,
                "lstTipoAbatimento": this.lstTipoAbatimentoSelected,
                "obs": this.contrato.obs,
                "idContrato": this.idContratoEditar,
                "codFilial": this.contrato.codFilial,
                "statusContrato": this.contrato.statusContrato
            }
            api.post("/Contrato/UpdateContract", data).then(r=>{
                if(r.status != 200){
                    this.$toast.error('Ocorreu um erro ao incluir o contrato, tente novamente.');
                }else{
                    this.$toast.success('Contrato editado com sucesso.');
                }
            })
        },
        exibirReajuste(){
            this.$bvModal.show("readjustment-detail");
        },
        addLocadorSelect(locador){
            if(!locador.checked){
                this.lstLocadorSelected.push(locador);
            }else{
                this.lstLocadorSelected = this.lstLocadorSelected.filter(a => a.codCfo !== locador.codCfo);
            }
        }
    },
    created(){
        if(this.idContratoEditar > 0){
            this.getContrato();
            this.getModelosContrato();
            this.getAllColigada();
            this.getAllMoeda();
            this.getAllNaturezaFinanceira();
            this.getAllConta();
        }        
    }
}
</script>

<style>

.labelform {
    display: flex;
    flex-direction: column;
}

#main {
    width: 95%;
    margin: 0 auto;
}

select {
    width: 200px;
    height: 25px;
}

.row-wrapper {
    display: grid;
    grid-template-columns: 20% 20% 20% 20% 20%;
    margin: 10px 0px;
    align-items: center;
}

.row-wrapper input {
    text-align: left;
    width: 200px;
    height: 25px;
}

input, select {
    text-align: left;
}

#tabsWrapper {
    padding-top: 18px;
}

#gridWrapper {
    display: grid;
    grid-template-columns: 50% 50%;
}

.gridTable {
    width: 100%;
    overflow: auto;
    table-layout: fixed;
}

.gridTable th {
    background: gray;
    line-height: 30px;
}

.gridTable td input{
    max-width: 100%;
}

#faixaFaturamentoGrid, #locadorGrid {
    padding: 10px 5px 30px 5px;
}

.titulo button {
    border: none;
    background-color: white;
}

#tabela2 {
    border: 1px solid #333;
    width: 99%;
    text-align: center;
}

#tabela2 th {
    background: gray;
    line-height: 17px;
}

th, tr, td {
    padding: 3px 10px;
}

ul {
    margin: 0;
    display: flex;
    justify-content: left;
    position: relative;
}

ul li {
    list-style-type: none;
    margin: 0;
    display: flex;
    border: 1px solid #000;
    position: relative;
    left: -40px;
}


ul li a {
    background: rgb(180, 180, 180);
    margin: 0;
    color: #333;
    text-decoration: none;
    padding: 0 10px;
    display: flex;
    border-right: #333;
}

ul li a:focus {
    background: #fff;
}

#linha6 {
    margin-top: 30px;
    border: 1px solid #000;
    padding: 75px;
}

#tabContent {
    text-align: center;
    width: 100%;
    border: 1px solid #333;
}

#tabContent th {
    background: gray;
}

#observacoes {
    width: 95%;
    height: 70px;
}

#linha7 {
    margin-top: 20px;
}

#linha8 {
    display: grid;
    grid-template-columns: 50% 25% 25%;
}

#btnPrestacaoContas, #btnReajustes {
    background: #fff;
    border-radius: 5px;
    margin-left: 20px;
    margin-top: 0;
    height: 30px;
}

#linha9 {
    display: flex;
    justify-content: right;
}

#btnCancelar, #btnSalvar {
    background: #fff;
    border-radius: 5px;
    padding: 5px 20px;
    margin-left: 20px;
}

/* Style the tabs */
.tabs {
    overflow: hidden;
    margin-left: 20px;
    margin-bottom: -2px; /*hide bottom border*/
    margin-top: 30px;
}

.tabs ul {
    list-style-type: none;
    margin-left: 20px;
}

.tabs a{
    float: left;
    cursor: pointer;
    padding: 12px 24px;
    transition: background-color 0.2s;
    border: 1px solid #ccc;
    border-right: none;
    background-color: #f1f1f1;
    border-radius: 10px 10px 0 0;
    font-weight: bold;
}
.tabs a:last-child { 
    border-right: 1px solid #ccc;
}

/* Change background color of tabs on hover */
.tabs a:hover {
    background-color: #aaa;
    color: #fff;
}

/* Styling for active tab */
.tabs a.active {
    background-color: #fff;
    color: #484848;
    border-bottom: 2px solid #fff;
    cursor: default;
}

/* Style the tab content */
.tabcontent {
    padding: 10px;
    border: 1px solid #ccc;
    border-radius: 10px;
    box-shadow: 3px 3px 6px #e1e1e1
}

.tabcontent .btn {
    border: none;
}

</style>