(ns question3.core
  (:gen-class))

(defn -main []
  (println "abs:" (Math/abs -42))
  (println "pow:" (Math/pow 2 10))

  (def langs (java.util.ArrayList.))
  (.add langs "Go")
  (.add langs "Clojure")
  (.add langs "Kotlin")
  (println "Size:" (.size langs))
  (println "First:" (.get langs 0))

  (def m (java.util.HashMap.))
  (.put m "id" 101)
  (println "id:" (.get m "id"))

  (prn (vec langs)))
