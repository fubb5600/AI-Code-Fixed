<template>
    <v-app>       
        <SidebarVue />
        <v-main>
            <v-container fluid class="page-wrapper">
                <RouterView />
            </v-container>
        </v-main>
    </v-app>
</template>


<script setup lang="ts">
    import { RouterView } from "vue-router";
    import { ref } from "vue";
    import SidebarVue from "./sidebar/Sidebar.vue";
</script>