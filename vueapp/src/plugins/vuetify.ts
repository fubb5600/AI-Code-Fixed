
import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import type { ThemeDefinition } from "vuetify";
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'

const Lighttheme: ThemeDefinition = {
    variables: {},
    colors: {
        primary: "#153d77",
        info: "#f7f7f7",
        success: "#05b187",
        accent: "#22668D",
        warning: "#f8f9fa",
        error: "#F06445",
        secondary: "#3B7DDD",
        customColor: "#FCAF1C"
    },
};

const vuetify = createVuetify({
    components,
    directives,
    theme: {
        themes: {
            light: Lighttheme,
        },
    },
    defaults: {
        VBtn: {
            color: "primary",
            flat: true,
            fontWeight: "400",
            rounded: "md",
        },
        VCard: {
            flat: true,
            elevation: 10,
        },
    },
})

export default vuetify;