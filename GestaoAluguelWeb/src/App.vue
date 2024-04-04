<template>
  <div id="app">
      <!-- <div v-if="!logado" @autenticado="Teste">
        <Login/>
      </div>
      <div v-else>
        <TheHeader/>
        <router-view @autenticado="Teste" /> -->
      <!-- <router-view @autenticado="LogarUsuario" /> -->
      <div v-if="logado">
        <TheHeader/>
      </div>
      <router-view @autenticado="LogarUsuario" />
  </div>
</template>

<script>
import TheHeader from './components/Menu.vue'

export default {
  components: { TheHeader },
  name: 'App',
  data() {
    return {  
        logado: false
    }
  },  
  methods: {
    LogarUsuario(){
      this.logado = true;
      this.$router.push({name: 'home'})
    }
  },
  mounted(){
    if(localStorage.logado === 'true'){
      this.logado = true;
    }
  }
}
</script>

<style>

</style>
