<template>
    <div>
        <table class="table">
            <thead>
                    <tr>
                        <th>Data Reajuste</th>
                        <th>Inicial</th>
                        <th>Final</th>
                        <th>Percentual</th>
                    </tr>
            </thead>
            <tbody>
                <tr v-for="histReadjust in historicoReajusteFaixa" :key="histReadjust.idContrato">
                    <td>{{histReadjust.dataReajuste | formatDate}}</td>
                    <td><money v-model="histReadjust.inicial" disabled></money></td>
                    <td><money v-model="histReadjust.final" disabled></money></td>
                    <td>{{histReadjust.percentual}}%</td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script>
export default {
    props:{
        historicoReajusteFaixa:{
            type: [],
            default: null
        }
    },
    name: 'DetalheReajusteFaixa'
}
</script>

<style>

</style>