<template>
    <div id="gridModal">
        <input type="text" v-model="txtPesquisa" name="buscar" id="buscar" placeholder="Pesquisar...">

        <b-table striped hover id="my-table" 
            :items="filteredRows" 
            :fields="fields"
            :per-page="20">
            
            <template #cell(select)="data">
                <b-form-group>
                    <input type="checkbox" v-model="data.item.checked" @change="onRowSelected(data.item)"/>
                </b-form-group>
            </template>
        </b-table>
    </div>
</template>

<script>

export default {
    props: {
        data:{
            type: [],
            default: null
        },
        dataSelected:{
            type: [],
            default: null
        },
        fields:{
            type: [],
            default: null
        },
        filterField:{
            type: [],
            default: null
        }
    },
    data() {
        return {
            currentPage: 1,
            rowsSelected: [],
            txtPesquisa: ""
        }
    },
    methods:{
        onRowSelected(item){            
            console.log(item);
            console.log(this.rowsSelected);
            if(item.checked){
                this.rowsSelected.push(item);
            }else{
                this.rowsSelected = this.rowsSelected.filter(a => a !== item);            
            }
            this.$emit("updateselected", this.rowsSelected);            
        }
    },
    computed:{
        filteredRows() {
            return this.data.filter(row => {
                var filter = this.filterField[0];
                const nomeFantasia = row[filter].toString().toLowerCase();
                const txtPesquisa = this.txtPesquisa.toLowerCase();
                return nomeFantasia.includes(txtPesquisa);
            })
        }
    },
    created(){
        this.dataSelected.forEach(element => {
            this.rowsSelected.push(element);
        });        
    }
}
</script>

<style>

#paginationModal {
    display: flex;
    flex-direction: row-reverse;
}

</style>