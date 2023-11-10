<template>
    <!--有下拉-->
    <v-list-group v-if="item.header"
                       :value="item.header"
                       color="primary">
             <template v-slot:activator="{props, isOpen}">
                 <v-list-item v-bind="props"
                              :prepend-icon="item.icon"
                              :title="item.header"></v-list-item>
             </template>
             <v-list-item v-for="(subItem, i) in item.subItems"
                          :key="i"
                          :title="subItem.title"
                          :value="subItem.title"
                          :to="subItem.to"></v-list-item>
         </v-list-group>

         <v-list-item v-else :prepend-icon="item.icon" :title="item.title" :to="item.to"></v-list-item>
</template>



    <script setup lang="ts">
        import { ref } from 'vue';
        import Icon from '../Icon.vue';

        const props = defineProps({
            item: Object,
            level: Number,
        });

        const open=ref(null);
    </script>
